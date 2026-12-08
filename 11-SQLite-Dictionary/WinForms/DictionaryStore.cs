using System.Runtime.InteropServices;

namespace WinFormsApp2;

internal sealed record DictionaryWord(long Id, string English, string Mongolian, string Russian);

// Uses the SQLite library bundled with Windows. No external package is needed.
internal sealed class DictionaryStore
{
    private readonly string wordsFile;
    private readonly string savedFile;

    internal static readonly (string English, string Mongolian, string Russian)[] Seed =
    {
        ("one", "нэг", "один"), ("two", "хоёр", "два"), ("three", "гурав", "три"),
        ("four", "дөрөв", "четыре"), ("five", "тав", "пять"), ("six", "зургаа", "шесть"),
        ("seven", "долоо", "семь"), ("eight", "найм", "восемь"),
        ("nine", "ес", "девять"), ("ten", "арав", "десять")
    };

    internal DictionaryStore(string folder)
    {
        Directory.CreateDirectory(folder);
        wordsFile = Path.Combine(folder, "toli.db");
        savedFile = Path.Combine(folder, "saved.db");
        using var db = Open();
        db.Transaction(() =>
        {
            db.Execute("CREATE TABLE IF NOT EXISTS words (id INTEGER PRIMARY KEY AUTOINCREMENT, english TEXT NOT NULL, mongolian TEXT NOT NULL, russian TEXT NOT NULL)");
            db.Execute("CREATE TABLE IF NOT EXISTS saved_data.saved_words (word_id INTEGER PRIMARY KEY)");
            db.Execute("CREATE TABLE IF NOT EXISTS dictionary_meta (key TEXT PRIMARY KEY)");
            db.Execute("INSERT OR IGNORE INTO dictionary_meta (key) VALUES ('seeded')");
            if (db.ChangedRows == 0) return;
            foreach (var w in Seed)
                db.Execute("INSERT INTO words (english, mongolian, russian) VALUES (?, ?, ?)", w.English, w.Mongolian, w.Russian);
        });
    }

    internal (List<DictionaryWord>, HashSet<long>) Load()
    {
        using var db = Open();
        var words = db.Read("SELECT id, english, mongolian, russian FROM words ORDER BY id",
            row => new DictionaryWord(row.Number(0), row.Text(1), row.Text(2), row.Text(3)));
        var saved = db.Read("SELECT s.word_id FROM saved_data.saved_words AS s JOIN words AS w ON w.id = s.word_id",
            row => row.Number(0)).ToHashSet();
        return (words, saved);
    }

    internal long Add(DictionaryWord w)
    {
        using var db = Open();
        db.Execute("INSERT INTO words (english, mongolian, russian) VALUES (?, ?, ?)", w.English, w.Mongolian, w.Russian);
        return db.LastId;
    }

    internal void Edit(DictionaryWord w)
    {
        using var db = Open();
        db.Execute("UPDATE words SET english = ?, mongolian = ?, russian = ? WHERE id = ?",
            w.English, w.Mongolian, w.Russian, w.Id);
    }

    internal void Delete(long id)
    {
        using var db = Open();
        db.Transaction(() =>
        {
            db.Execute("DELETE FROM saved_data.saved_words WHERE word_id = ?", id);
            db.Execute("DELETE FROM words WHERE id = ?", id);
        });
    }

    internal void SetSaved(long id, bool value)
    {
        using var db = Open();
        if (value)
            db.Execute("INSERT OR IGNORE INTO saved_data.saved_words SELECT id FROM words WHERE id = ?", id);
        else
            db.Execute("DELETE FROM saved_data.saved_words WHERE word_id = ?", id);
    }

    private SqliteConnection Open()
    {
        var db = new SqliteConnection(wordsFile);
        try
        {
            db.Execute("ATTACH DATABASE ? AS saved_data", savedFile);
            return db;
        }
        catch { db.Dispose(); throw; }
    }
}

internal sealed class SqliteConnection : IDisposable
{
    private IntPtr handle;
    internal long LastId => Native.LastId(handle);
    internal int ChangedRows => Native.Changes(handle);

    internal SqliteConnection(string file)
    {
        int result = Native.Open(file, out handle);
        if (result != 0)
        {
            var error = Error();
            Dispose();
            throw error;
        }
        Native.BusyTimeout(handle, 5000);
    }

    internal void Execute(string sql, params object[] values)
    {
        using var statement = Prepare(sql, values);
        if (Native.Step(statement.Handle) != 101) throw Error();
    }

    internal List<T> Read<T>(string sql, Func<SqliteStatement, T> convert)
    {
        using var statement = Prepare(sql, Array.Empty<object>());
        var rows = new List<T>();
        int result;
        while ((result = Native.Step(statement.Handle)) == 100) rows.Add(convert(statement));
        if (result != 101) throw Error();
        return rows;
    }

    internal void Transaction(Action action)
    {
        Execute("BEGIN IMMEDIATE");
        try { action(); Execute("COMMIT"); }
        catch
        {
            try { Execute("ROLLBACK"); } catch (InvalidOperationException) { }
            throw;
        }
    }

    private SqliteStatement Prepare(string sql, object[] values)
    {
        if (Native.Prepare(handle, sql, -1, out var prepared, IntPtr.Zero) != 0) throw Error();
        var statement = new SqliteStatement(prepared);
        try
        {
            for (int i = 0; i < values.Length; i++)
            {
                int code = values[i] switch
                {
                    long number => Native.BindNumber(prepared, i + 1, number),
                    string text => Native.BindText(prepared, i + 1, text, -1, new IntPtr(-1)),
                    _ => throw new ArgumentException("Unsupported SQLite parameter.")
                };
                if (code != 0) throw Error();
            }
            return statement;
        }
        catch { statement.Dispose(); throw; }
    }

    private InvalidOperationException Error() => new(
        Marshal.PtrToStringUTF8(Native.Error(handle)) ?? "SQLite өгөгдлийг уншиж чадсангүй.");

    public void Dispose()
    {
        if (handle == IntPtr.Zero) return;
        Native.Close(handle);
        handle = IntPtr.Zero;
    }
}

internal sealed class SqliteStatement(IntPtr handle) : IDisposable
{
    internal IntPtr Handle { get; } = handle;
    internal long Number(int index) => Native.ColumnNumber(Handle, index);
    internal string Text(int index) =>
        Marshal.PtrToStringUTF8(Native.ColumnText(Handle, index)) ?? "";
    public void Dispose() => Native.FinalizeStatement(Handle);
}

internal static class Native
{
    private const string Library = "winsqlite3.dll";

    [DllImport(Library, EntryPoint = "sqlite3_open", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Open([MarshalAs(UnmanagedType.LPUTF8Str)] string file, out IntPtr database);
    [DllImport(Library, EntryPoint = "sqlite3_close", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Close(IntPtr database);
    [DllImport(Library, EntryPoint = "sqlite3_busy_timeout", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int BusyTimeout(IntPtr database, int milliseconds);
    [DllImport(Library, EntryPoint = "sqlite3_prepare_v2", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Prepare(IntPtr database, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql,
        int byteCount, out IntPtr statement, IntPtr tail);
    [DllImport(Library, EntryPoint = "sqlite3_step", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Step(IntPtr statement);
    [DllImport(Library, EntryPoint = "sqlite3_finalize", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int FinalizeStatement(IntPtr statement);
    [DllImport(Library, EntryPoint = "sqlite3_bind_int64", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int BindNumber(IntPtr statement, int index, long value);
    [DllImport(Library, EntryPoint = "sqlite3_bind_text", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int BindText(IntPtr statement, int index, [MarshalAs(UnmanagedType.LPUTF8Str)] string value,
        int byteCount, IntPtr cleanup);
    [DllImport(Library, EntryPoint = "sqlite3_column_int64", CallingConvention = CallingConvention.Cdecl)]
    internal static extern long ColumnNumber(IntPtr statement, int index);
    [DllImport(Library, EntryPoint = "sqlite3_column_text", CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr ColumnText(IntPtr statement, int index);
    [DllImport(Library, EntryPoint = "sqlite3_errmsg", CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr Error(IntPtr database);
    [DllImport(Library, EntryPoint = "sqlite3_last_insert_rowid", CallingConvention = CallingConvention.Cdecl)]
    internal static extern long LastId(IntPtr database);
    [DllImport(Library, EntryPoint = "sqlite3_changes", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Changes(IntPtr database);
}
