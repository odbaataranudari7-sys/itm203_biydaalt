using System.Media;

namespace BujinEnglish;

class MainForm : Form
{
    List<Word> words = new();
    int index, carrots;
    bool firstTry, busy;

    public MainForm()
    {
        Text = "Бөжин туулайн англи хэл";
        ClientSize = new Size(900, 600);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Load += (s, e) =>
        {
            try { ShowHome(); }
            catch (Exception ex) { MessageBox.Show("Өгөгдлийн сантай холбогдож чадсангүй:\n" + ex.Message); Close(); }
        };
    }

    // ---------- 1. Оршил ----------
    void ShowHome()
    {
        var (total, friends) = Db.Progress();
        NewScreen(Color.LightSkyBlue);
        AddText("Бөжин туулайн ертөнц", 15, 30);
        AddPicture("bunny", 370, 85, 160);
        AddText("Сайн уу! Би Бөжин. Надад лууван цуглуулахад туслаач!\n" +
                "1) 5 шинэ үгийг сонсож, давтаж хэлээрэй.\n" +
                "2) Дараа нь сонссон үгийнхээ зургийг дараарай.\n" +
                "Эхний удаад зөв олбол 1 лууван. 3 лууван цуглуулбал шинэ найз ирнэ!", 255, 14, 130);

        AddText($"Чиний лууван: {total}     Найзууд: {Math.Min(friends, 6)}/6", 390, 14);
        for (int i = 1; i <= 6; i++)   // нээгдээгүй найз "?" хэвээр байна
        {
            if (i <= friends) AddPicture($"friend{i}", 150 + i * 80, 430, 70);
            else AddButton("?", 150 + i * 80, 430, 70, 70, () => { });
        }

        AddButton("Дахин сонсох", 230, 520, 200, 60, () => Play("intro"));
        AddButton("Тоглох ▶", 470, 520, 200, 60, StartGame);
        Play("intro");
    }

    void StartGame()
    {
        words = Db.RandomWords();
        index = 0;
        carrots = 0;
        ShowLearn();
    }

    // ---------- 2. Үг сурах ----------
    void ShowLearn()
    {
        var w = words[index];
        NewScreen(Color.LemonChiffon);
        AddText($"Шинэ үг {index + 1}/5: сонсоод чангаар давтаарай", 20, 18);
        AddPicture(w.English, 350, 90, 200);
        AddText(w.English, 310, 40, 80);
        AddText(w.Mongolian, 400, 22);
        AddButton("🔊 Сонсох", 230, 500, 200, 60, () => Play(w.English));
        AddButton("Дараах ▶", 470, 500, 200, 60, () =>
        {
            index++;
            if (index < words.Count) ShowLearn();
            else
            {
                index = 0;
                words = words.OrderBy(x => Random.Shared.Next()).ToList();
                ShowQuiz();
            }
        });
        Play(w.English);
    }

    // ---------- 3. Тоглоом: сонсоод зургийг ол ----------
    void ShowQuiz()
    {
        var answer = words[index];
        firstTry = true;
        busy = false;
        NewScreen(Color.Honeydew);
        AddText($"Сонсоод зөв зургийг дар!   ({index + 1}/5)", 30, 22);
        for (int i = 0; i < carrots; i++) AddPicture("carrot", 300 + i * 60, 100, 55);

        // 1 зөв, 2 буруу хариултыг холино
        var choices = words.Where(w => w != answer).OrderBy(x => Random.Shared.Next()).Take(2)
                           .Append(answer).OrderBy(x => Random.Shared.Next()).ToList();
        for (int i = 0; i < 3; i++)
        {
            var choice = choices[i];
            var button = AddButton("", 90 + i * 255, 200, 210, 210, () => Check(choice == answer));
            button.BackgroundImage = LoadImage(choice.English);
            button.BackgroundImageLayout = ImageLayout.Zoom;
        }

        AddButton("🔊 Дахин сонсох", 325, 480, 250, 60, () => Play(answer.English));
        Play(answer.English);
    }

    async void Check(bool correct)
    {
        if (busy) return;   // дуу дуусахаас өмнө дахин дарахаас сэргийлнэ
        busy = true;

        if (!correct)
        {
            firstTry = false;
            await PlayAndWait("again");
            await PlayAndWait(words[index].English);
            busy = false;
            return;
        }

        if (firstTry) carrots++;
        AddText("⭐ Сайн байна! ⭐", 420, 28);
        await PlayAndWait($"praise{Random.Shared.Next(1, 4)}");
        index++;
        if (index < words.Count) ShowQuiz();
        else ShowFinish();
    }

    // ---------- 4. Шагнал ----------
    void ShowFinish()
    {
        int friends = Db.Progress().Friends;
        bool newFriend = carrots >= 3 && friends < 6;
        Db.Save(carrots, newFriend ? 1 : 0);

        NewScreen(Color.MistyRose);
        AddText("Баяр хүргэе! Чи чадлаа!", 30, 30);
        AddText($"Чи {carrots} лууван цуглууллаа", 100, 20);
        for (int i = 0; i < carrots; i++) AddPicture("carrot", 285 + i * 68, 160, 60);

        if (newFriend)
        {
            AddText("🎁 Шинэ найз ирлээ!", 240, 24);
            AddPicture($"friend{friends + 1}", 370, 295, 160);
        }
        else AddPicture("bunny", 370, 270, 160);

        AddText(friends + (newFriend ? 1 : 0) < 6 ? "Дараагийн нууц найз хэн бол? 🤔" : "Чи бүх найзаа цуглууллаа! 🏆", 465, 18);
        AddButton("Нүүр хуудас", 230, 520, 200, 60, ShowHome);
        AddButton("Дахиад тоглох ▶", 470, 520, 200, 60, StartGame);
        Play("finish");
    }

    // ---------- Туслах функцууд ----------
    void NewScreen(Color color)
    {
        Controls.Clear();
        BackColor = color;
    }

    void AddText(string text, int y, int size, int height = 55) =>
        Controls.Add(new Label
        {
            Text = text, Bounds = new Rectangle(0, y, 900, height),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", size, FontStyle.Bold), ForeColor = Color.DarkSlateBlue
        });

    void AddPicture(string name, int x, int y, int size) =>
        Controls.Add(new PictureBox
        {
            Image = LoadImage(name), Bounds = new Rectangle(x, y, size, size),
            SizeMode = PictureBoxSizeMode.Zoom
        });

    Button AddButton(string text, int x, int y, int width, int height, Action click)
    {
        var b = new Button
        {
            Text = text, Bounds = new Rectangle(x, y, width, height),
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            BackColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
        b.Click += (s, e) => click();
        Controls.Add(b);
        return b;
    }

    static Image LoadImage(string name) =>
        Image.FromFile(Path.Combine(AppContext.BaseDirectory, "images", name + ".png"));

    static SoundPlayer Sound(string name) =>
        new(Path.Combine(AppContext.BaseDirectory, "sounds", name + ".wav"));

    static void Play(string name) => Sound(name).Play();

    static Task PlayAndWait(string name) => Task.Run(() => Sound(name).PlaySync());
}
