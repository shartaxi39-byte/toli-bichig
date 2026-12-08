using System.Text;
using WinFormsApp2;

Console.OutputEncoding = Encoding.UTF8;
string target = args.Length == 1 ? Path.GetFullPath(args[0])
    : Path.Combine(Environment.CurrentDirectory, "Result-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(target);
string wordsFile = Path.Combine(target, "toli.db");
string savedFile = Path.Combine(target, "saved.db");
if (File.Exists(wordsFile) || File.Exists(savedFile))
    throw new IOException("Database files already exist. Choose a new output directory.");

using var db = new SqliteConnection(wordsFile);
db.Execute("ATTACH DATABASE ? AS sv", savedFile);
db.Transaction(() =>
{
    db.Execute("CREATE TABLE words (id INTEGER PRIMARY KEY AUTOINCREMENT, eng TEXT NOT NULL, mon TEXT NOT NULL, rus TEXT NOT NULL)");
    db.Execute("CREATE TABLE sv.saved_words (id INTEGER PRIMARY KEY, eng TEXT NOT NULL, mon TEXT NOT NULL, rus TEXT NOT NULL, saved_at TEXT DEFAULT CURRENT_TIMESTAMP)");
    foreach (var w in DictionaryStore.Seed)
        db.Execute("INSERT INTO words (eng, mon, rus) VALUES (?, ?, ?)", w.English, w.Mongolian, w.Russian);
    int SeedCount() => (int)db.Read("SELECT COUNT(*) FROM words", r => r.Number(0)).Single();
    if (SeedCount() != 10) throw new InvalidOperationException("Seed count");
    var matches = db.Read("SELECT eng FROM words WHERE eng LIKE '%t%' OR mon LIKE '%т%' ORDER BY id", r => r.Text(0));
    Console.WriteLine("Хайлтын үр дүн: " + string.Join(", ", matches));
    if (!matches.SequenceEqual(new[] { "two", "three", "five", "eight", "ten" })) throw new InvalidOperationException("Search");
    db.Execute("UPDATE words SET mon = ? WHERE eng = ?", "нэгэн", "one");
    if (db.Read("SELECT mon FROM words WHERE eng='one'", r => r.Text(0)).Single() != "нэгэн") throw new InvalidOperationException("Update");
    db.Execute("INSERT INTO words (eng, mon, rus) VALUES (?, ?, ?)", "zero", "тэг", "ноль");
    db.Execute("DELETE FROM words WHERE eng = ?", "zero");
    if (SeedCount() != 10) throw new InvalidOperationException("Delete");
    db.Execute("INSERT INTO words (eng, mon, rus) VALUES (?, ?, ?)", "zero", "тэг", "ноль");
    db.Execute("INSERT OR IGNORE INTO sv.saved_words (id, eng, mon, rus) SELECT id, eng, mon, rus FROM words WHERE eng='five'");
    var bookmark = db.Read("SELECT mon FROM sv.saved_words", r => r.Text(0)).Single();
    if (SeedCount() != 11 || bookmark != "тав") throw new InvalidOperationException("Saved words");
    Console.WriteLine("11 үндсэн үг, 1 санасан үг (five · тав · пять).");
});
Console.WriteLine("Үр дүн: " + target);