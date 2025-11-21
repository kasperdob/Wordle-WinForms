namespace WinFormsWordle
{
    public partial class Form1 : Form
    {
        List<string> _words;
        string _secretWord;
        TextBox[,] _textBoxTable;

        int _indexI;
        int _indexJ;

        public Form1()
        {
            _textBoxTable = new TextBox[6, 6];
            InitializeComponent();
            FillTextboxTable();
            Start();
        }

        void ReadWords()
        {
            try
            {
                var lines = File.ReadAllLines("words.txt");
                _words = lines.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie mo¿na odczytaæ danych z pliku");
            }
        }

        private void Start()
        {
            _indexI = 0;
            _indexJ = 0;

            ReadWords();
            GenerateRandomWord();
        }

        private bool CompareWords(string sectretWord, string userWord)
        {
            if (sectretWord.ToUpper() == userWord.ToUpper())
            {
                return true;
            }

            char[] secretChars = sectretWord.ToUpper().ToCharArray();
            char[] userChars = userWord.ToUpper().ToCharArray();

            for (int i = 0; i < userChars.Length; i++)
            {
                char userChar = userChars[i];
                char secretChar = secretChars[i];

                if (userChar == secretChar)
                {
                    //zaznacz checkbox na zielone
                    _textBoxTable[_indexI, i].BackColor = Color.Green;
                }
                else if (secretChars.Contains(userChar))
                {
                    //zaznacz checkbox na ¿ó³to
                    _textBoxTable[_indexI, i].BackColor = Color.Yellow;
                }
            }
            return false;
        }

        private void GenerateRandomWord()
        {
            var rand = new Random();
            int index = rand.Next(0, _words.Count);
            _secretWord = _words[index];
        }

        private void FillTextBox(char sign)
        {
            if (_indexJ > 5)
            {
                return;
            }

            if (_indexI > 5)
            {
                EndGame(false);
                return;
            }

            var textBox = _textBoxTable[_indexI, _indexJ];
            textBox.Text = sign.ToString();

            _indexJ++;
        }

        private void ClearForm()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    _textBoxTable[i, j].Text = "";
                    _textBoxTable[i, j].BackColor = Color.White;
                }
            }
        }

        private void EndGame(bool isWin)
        {
            if (isWin)
            {
                MessageBox.Show("Wygra³eœ!");
            }
            else
            {
                MessageBox.Show($"Przegra³eœ, wylosowane s³owo to: {_secretWord}");
            }
            ClearForm();
            Start();
        }

        private void FillTextboxTable()
        {
            _textBoxTable[0, 0] = textBox11;
            _textBoxTable[0, 1] = textBox12;
            _textBoxTable[0, 2] = textBox13;
            _textBoxTable[0, 3] = textBox14;
            _textBoxTable[0, 4] = textBox15;
            _textBoxTable[0, 5] = textBox16;

            _textBoxTable[1, 0] = textBox21;
            _textBoxTable[1, 1] = textBox22;
            _textBoxTable[1, 2] = textBox23;
            _textBoxTable[1, 3] = textBox24;
            _textBoxTable[1, 4] = textBox25;
            _textBoxTable[1, 5] = textBox26;

            _textBoxTable[2, 0] = textBox31;
            _textBoxTable[2, 1] = textBox32;
            _textBoxTable[2, 2] = textBox33;
            _textBoxTable[2, 3] = textBox34;
            _textBoxTable[2, 4] = textBox35;
            _textBoxTable[2, 5] = textBox36;

            _textBoxTable[3, 0] = textBox41;
            _textBoxTable[3, 1] = textBox42;
            _textBoxTable[3, 2] = textBox43;
            _textBoxTable[3, 3] = textBox44;
            _textBoxTable[3, 4] = textBox45;
            _textBoxTable[3, 5] = textBox46;

            _textBoxTable[4, 0] = textBox51;
            _textBoxTable[4, 1] = textBox52;
            _textBoxTable[4, 2] = textBox53;
            _textBoxTable[4, 3] = textBox54;
            _textBoxTable[4, 4] = textBox55;
            _textBoxTable[4, 5] = textBox56;

            _textBoxTable[5, 0] = textBox61;
            _textBoxTable[5, 1] = textBox62;
            _textBoxTable[5, 2] = textBox63;
            _textBoxTable[5, 3] = textBox64;
            _textBoxTable[5, 4] = textBox65;
            _textBoxTable[5, 5] = textBox66;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox11.Text = "a";
        }

        private void buttonA_Click(object sender, EventArgs e)
        {
            FillTextBox('A');
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonQ_Click(object sender, EventArgs e)
        {
            FillTextBox('Q');
        }

        private void buttonW_Click(object sender, EventArgs e)
        {
            FillTextBox('W');
        }

        private void buttonE_Click(object sender, EventArgs e)
        {
            FillTextBox('E');
        }

        private void buttonR_Click(object sender, EventArgs e)
        {
            FillTextBox('R');
        }

        private void buttonT_Click(object sender, EventArgs e)
        {
            FillTextBox('T');
        }

        private void buttonY_Click(object sender, EventArgs e)
        {
            FillTextBox('Y');
        }

        private void buttonU_Click(object sender, EventArgs e)
        {
            FillTextBox('U');
        }

        private void buttonI_Click(object sender, EventArgs e)
        {
            FillTextBox('I');
        }

        private void buttonO_Click(object sender, EventArgs e)
        {
            FillTextBox('O');
        }

        private void buttonP_Click(object sender, EventArgs e)
        {
            FillTextBox('P');
        }

        private void buttonS_Click(object sender, EventArgs e)
        {
            FillTextBox('S');
        }

        private void buttonD_Click(object sender, EventArgs e)
        {
            FillTextBox('D');
        }

        private void buttonF_Click(object sender, EventArgs e)
        {
            FillTextBox('F');
        }

        private void buttonG_Click(object sender, EventArgs e)
        {
            FillTextBox('G');
        }

        private void buttonH_Click(object sender, EventArgs e)
        {
            FillTextBox('H');
        }

        private void buttonJ_Click(object sender, EventArgs e)
        {
            FillTextBox('J');
        }

        private void buttonK_Click(object sender, EventArgs e)
        {
            FillTextBox('K');
        }

        private void buttonL_Click(object sender, EventArgs e)
        {
            FillTextBox('L');
        }

        private void buttonZ_Click(object sender, EventArgs e)
        {
            FillTextBox('Z');
        }

        private void buttonX_Click(object sender, EventArgs e)
        {
            FillTextBox('X');
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            FillTextBox('C');
        }

        private void buttonV_Click(object sender, EventArgs e)
        {
            FillTextBox('V');
        }

        private void buttonB_Click(object sender, EventArgs e)
        {
            FillTextBox('B');
        }

        private void buttonN_Click(object sender, EventArgs e)
        {
            FillTextBox('N');
        }

        private void buttonM_Click(object sender, EventArgs e)
        {
            FillTextBox('M');
        }

        private void buttonAA_Click(object sender, EventArgs e)
        {
            FillTextBox('¥');
        }

        private void buttonCC_Click(object sender, EventArgs e)
        {
            FillTextBox('Æ');
        }

        private void buttonEE_Click(object sender, EventArgs e)
        {
            FillTextBox('Ê');
        }

        private void buttonLL_Click(object sender, EventArgs e)
        {
            FillTextBox('£');
        }

        private void buttonNN_Click(object sender, EventArgs e)
        {
            FillTextBox('Ñ');
        }

        private void buttonOO_Click(object sender, EventArgs e)
        {
            FillTextBox('Ó');
        }

        private void buttonSS_Click(object sender, EventArgs e)
        {
            FillTextBox('Œ');
        }

        private void buttonZX_Click(object sender, EventArgs e)
        {
            FillTextBox('');
        }

        private void buttonZZ_Click(object sender, EventArgs e)
        {
            FillTextBox('¯');
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if (_indexJ != 6)
            {
                MessageBox.Show("Za ma³o liter");
                return;
            }

            if (_indexI > 5)
            {
                EndGame(false);
                return;
            }

            string userWord = GetUserWord();

            var win = CompareWords(_secretWord, userWord);

            if (win)
            {
                EndGame(true);
                return;
            }

            _indexI++;
            _indexJ = 0;
        }

        private string GetUserWord()
        {
            string userWord = "";

            for (int j = 0; j < 6; j++)
            {
                string letter = _textBoxTable[_indexI, j].Text;
                userWord += letter;
            }

            return userWord;
        }

        private void buttonBackspace_Click(object sender, EventArgs e)
        {
            if (_indexJ == 0)
            {
                return;
            }
            _textBoxTable[_indexI, _indexJ - 1].Text = "";
            _indexJ--;
        }
    }
}
