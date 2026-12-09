using Microsoft.Data.SqlClient;

namespace BujinEnglish;

record Word(string English, string Mongolian);

static class Db
{
    // SQL Server-ийн нэр өөр бол зөвхөн энэ мөрийг солино
    const string Conn = @"Server=DESKTOP-6QR5LVL;Database=BujinEnglish;Integrated Security=true;TrustServerCertificate=true";
    static SqlConnection Open()
    {
        var c = new SqlConnection(Conn);
        c.Open();
        return c;
    }

    // Санамсаргүй 5 үг авна
    public static List<Word> RandomWords()
    {
        var list = new List<Word>();
        using var c = Open();
        using var r = new SqlCommand("SELECT TOP 5 English, Mongolian FROM Words ORDER BY NEWID()", c).ExecuteReader();
        while (r.Read()) list.Add(new Word(r.GetString(0), r.GetString(1)));
        return list;
    }

    // Нийт лууван, найзуудын тоо
    public static (int Carrots, int Friends) Progress()
    {
        using var c = Open();
        using var r = new SqlCommand("SELECT Carrots, Friends FROM Player WHERE Id = 1", c).ExecuteReader();
        r.Read();
        return (r.GetInt32(0), r.GetInt32(1));
    }

    public static void Save(int carrots, int newFriends)
    {
        using var c = Open();
        var cmd = new SqlCommand("UPDATE Player SET Carrots = Carrots + @c, Friends = Friends + @f WHERE Id = 1", c);
        cmd.Parameters.AddWithValue("@c", carrots);
        cmd.Parameters.AddWithValue("@f", newFriends);
        cmd.ExecuteNonQuery();
    }
}
