-- Ажилласан SQLite нөхцөл, өөрчлөлтийн жишээ. Эхлээд SqlLab11 төслийг ажиллуулж DB-файлуудыг үүсгэнэ.
SELECT id, eng, mon, rus FROM words ORDER BY id;
SELECT id, eng, mon, rus FROM words WHERE eng LIKE '%t%' OR mon LIKE '%т%' ORDER BY id;
UPDATE words SET mon = 'нэгэн' WHERE eng = 'one';
SELECT id, eng, mon, rus FROM words WHERE eng = 'one';
SELECT COUNT(*) FROM words WHERE eng = 'zero';
-- Бичилтийн туршилтыг үндсэн сангийн нөөц хуулбар дээр хийнэ.
ATTACH DATABASE 'saved.db' AS sv;
SELECT id, eng, mon, rus, saved_at FROM sv.saved_words;