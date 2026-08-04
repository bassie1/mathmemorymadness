namespace MathMadnessApp
{
    public partial class frmMathMadness : Form
    {
        private Button selectedQuestionButton = null;
        private Button selectedAnswerButton = null;
        List<Button> lstquestionbuttons;
        List<String> lstquestions;
        List<Button> lstanswerbuttons;
        List<string> lstanswers;
        enum PlayerEnum { Player1, Player2 }
        PlayerEnum currentplayer = PlayerEnum.Player1;
        //AS This isn't used, remove it
        bool Iscorrect = false;
        int player1points = 0;
        int player2points = 0;
        public frmMathMadness()
        {
            InitializeComponent();
            lstquestionbuttons = new() { btnQ1, btnQ2, btnQ3, btnQ4, btnQ5, btnQ6, btnQ7, btnQ8 };
            lstquestions = new() { "1+1", "2+2", "3+3", "4+4", "5+5", "6+6", "7+7", "8+8" };
            lstanswerbuttons = new() { btnA1, btnA2, btnA3, btnA4, btnA5, btnA6, btnA7, btnA8 };
            lstanswers = new() { "2", "4", "6", "8", "10", "12", "14", "16" };
            btnStart.Click += BtnStart_Click;
            btnNewTurn.Click += BtnNewTurn_Click;
            ButtonEventHandlers();

        }

        private void ButtonEventHandlers()
        {
            foreach (Button btn in lstquestionbuttons)
            {
                btn.Click += QuestionButton_Click;
            }
            foreach (Button btn in lstanswerbuttons)
            {
                btn.Click += AnswerButton_Click;
            }
        }

        private void AssignQuestionValues()
        {
            Random rnd = new();
            List<string> availableQuestions = new(lstquestions);

            foreach (Button btn in lstquestionbuttons)
            {
                if (availableQuestions.Count == 0)
                    break;
                int index = rnd.Next(availableQuestions.Count);
                btn.Tag = availableQuestions[index];
                availableQuestions.RemoveAt(index);
            }
        }

        private void AssignAnswerValues()
        {
            Random rnd = new();
            List<string> availableAnswers = new(lstanswers);

            foreach (Button btn in lstanswerbuttons)
            {
                if (availableAnswers.Count == 0)
                    break;
                int index = rnd.Next(availableAnswers.Count);
                btn.Tag = availableAnswers[index];
                availableAnswers.RemoveAt(index);
            }
        }

        private void QuestionButton_Click(object sender, EventArgs e)
        {
            selectedQuestionButton = sender as Button;
            if (sender is Button clickedButton && clickedButton.Tag != null)
            {
                clickedButton.Text = clickedButton.Tag.ToString();
                foreach (Button btn in lstquestionbuttons)
                {
                    btn.Enabled = btn == clickedButton;
                }
                foreach (Button btn in lstanswerbuttons)
                {
                    btn.Enabled = true;
                }
            }
        }

        private void AnswerButton_Click(object sender, EventArgs e)
        {
            selectedAnswerButton = sender as Button;
            if (sender is Button clickedButton && clickedButton.Tag != null)
            {
                clickedButton.Text = clickedButton.Tag.ToString();
                foreach (Button btn in lstanswerbuttons)
                {
                    btn.Enabled = btn == clickedButton;
                }
                btnNewTurn.Enabled = true;
                CheckIfCorrectMatch();
                ChangeBackColor();
                CalculatePlayerPoints();
                CheckForWinner();
            }
        }

        private bool CheckIfCorrectMatch()
        {
            string question = selectedQuestionButton.Tag as string;
            string answer = selectedAnswerButton.Tag as string;

            int questionIndex = lstquestions.IndexOf(question);
            int answerIndex = lstanswers.IndexOf(answer);
            return questionIndex == answerIndex;
        }

        private void ChangeBackColor()
        {
            if (CheckIfCorrectMatch())
            {
                selectedQuestionButton.BackColor = Color.Green;
                selectedAnswerButton.BackColor = Color.Green;
            }
            else
            {
                selectedQuestionButton.BackColor = Color.Red;
                selectedAnswerButton.BackColor = Color.Red;
            }
        }

        private void CalculatePlayerPoints()
        {
            if (CheckIfCorrectMatch())
            {
        //AS It would be better to have logic which player it is by using the player enum
                if (lblPlayer1.BackColor == Color.Pink)
                {
                    player1points++;
                    lblPlayer1Points.Text = player1points.ToString();
                }
                else if (lblPlayer2.BackColor == Color.Pink)
                {
                    player2points++;
                    lblPlayer2Points.Text = player2points.ToString();
                }
            }
        }
        private void CheckForWinner()
        {
            if(lstquestionbuttons.All (btn => btn.BackColor == Color.Green) 
                && lstanswerbuttons.All (btn => btn.BackColor == Color.Green))
            {
                btnNewTurn.Enabled = false;
                //AS You already instantiated an int for the players points, use it here instead of parsing the value from the label
                int player1 = int.Parse(lblPlayer1Points.Text);
                int player2 = int.Parse(lblPlayer2Points.Text);
                if (player1 > player2)
                {
                    lblWinner.Text = lblWinner.Text + " Player 1!".ToString();
                }
                else if (player2 > player1)
                {
                    lblWinner.Text = lblWinner.Text + " Player 2!".ToString();
                }
                else
                {
                    lblWinner.Text = "Tie!".ToString();
                }
            }
        }

        private void StartSetup()
        {
            foreach (Button btn in lstquestionbuttons)
            {
                btn.Enabled = true;
                btn.Text = "?";
                btn.BackColor = Color.White;
            }
            foreach (Button btn in lstanswerbuttons)
            {
                btn.Enabled = false;
                btn.Text = "!";
                btn.BackColor = Color.White;
            }
            lblPlayer1Points.Text = "0";
            lblPlayer2Points.Text = "0";
            lblWinner.Text = "Winner:";
            AssignQuestionValues();
            AssignAnswerValues();
            lblPlayer1.BackColor = Color.Pink;
            lblPlayer2.BackColor = Color.White;
        }

        private void NewTurn()
        {
            btnNewTurn.Enabled = false;
            currentplayer = currentplayer == PlayerEnum.Player1 ? PlayerEnum.Player2 : PlayerEnum.Player1;

            if (currentplayer == PlayerEnum.Player1)
            {
                lblPlayer1.BackColor = Color.Pink;
                lblPlayer2.BackColor = Color.White;
            }
            else
            {
                lblPlayer1.BackColor = Color.White;
                lblPlayer2.BackColor = Color.Pink;
            }

            foreach (Button btn in lstquestionbuttons)
            {
                btn.Enabled = true;
            }

            if (CheckIfCorrectMatch() == false)
            {
                foreach (Button btn in lstquestionbuttons)
                {
                    if (btn.BackColor != Color.Green)
                    {
                        btn.Text = "?";
                        btn.BackColor = Color.White;
                    }
                }
                foreach (Button btn in lstanswerbuttons)
                {
                    if (btn.BackColor != Color.Green)
                    {
                        btn.Text = "!";
                        btn.BackColor = Color.White;
                    }
                }
            }
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            StartSetup();
        }

        private void BtnNewTurn_Click(object? sender, EventArgs e)
        {
            NewTurn();
        }
    }
}