using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Quiz : MonoBehaviour
{
    [Header("Questions")]
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] List<QuestionSO> questions = new List<QuestionSO>();
    QuestionSO currentQuestion;
    [Header("Answers")]
    [SerializeField] GameObject[] answerButtons;
    [SerializeField] Button skipButton;
    int correctAnswerIndex;
    bool hasAnsweredEarly = true;

    [Header("Button Colors")]
    [SerializeField] Sprite defaultAnswerSprite;
    [SerializeField] Sprite correctAnswerSprite;

    [Header("Timer")]
    [SerializeField] Image timerImage;
    Timer timer;

    [Header("Scoring")]
    [SerializeField] TextMeshProUGUI scoreText;
    ScoreKeeper scoreKeeper;

    [Header("ProgressBar")]
    [SerializeField] Slider progressBar;
    [SerializeField] Image progressBarFill;
    public bool isComplete;


    void Awake()
    {
        timer = FindFirstObjectByType<Timer>();
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();

        progressBar.maxValue = questions.Count;
        progressBar.value = 0;
        progressBarFill.enabled = false;

        scoreText.text = "Score: 0%";

        SetButtonState(false);
    }


    void Start()
    {
        AudioManager.Instance.PlayQuizMusic();
    }

    void PickRandomQuestion()
    {
        int index = Random.Range(0, questions.Count);
        currentQuestion = questions[index];
        questions.RemoveAt(index);
    }


    void LateUpdate()
    {
        timerImage.fillAmount = timer.fillFraction;

        if (isComplete)
        {
            return;
        }

        if (timer.loadNextQuestion)
        {
            timer.loadNextQuestion = false;

            if (progressBar.value >= progressBar.maxValue)
            {
                isComplete = true;
                return;
            }

            hasAnsweredEarly = false;
            GetNextQuestion();
        }
        else if (!hasAnsweredEarly && !timer.isAnsweringQuestion)
        {
            ResolveQuestion(-1, "Time's up!");
        }
    }



    public void OnAnswerSelected(int index)
    {
        if (hasAnsweredEarly || !timer.isAnsweringQuestion)
        {
            return;
        }

        if (index < 0 || index >= answerButtons.Length)
        {
            return;
        }

        ResolveQuestion(index);
    }

    public void OnSkipQuestion()
    {
        if (hasAnsweredEarly || !timer.isAnsweringQuestion)
        {
            return;
        }

        ResolveQuestion(-1, "Question skipped!");
    }


    void ResolveQuestion(int index, string message = "")
    {
        if (hasAnsweredEarly || currentQuestion == null)
        {
            return;
        }

        hasAnsweredEarly = true;

        AudioManager.Instance.PauseMusic();

        if (index == currentQuestion.GetCorrectAnswerIndex())
        {
            AudioManager.Instance.PlayCorrectSFX();
        }
        else if (index >= 0)
        {
            AudioManager.Instance.PlayWrongSFX();
        }

        DisplayAnswer(index);

        if (index == -1)
        {
            string correctAnswer = currentQuestion.GetAnswer(
                currentQuestion.GetCorrectAnswerIndex()
            );

            questionText.text = message +
                "\nThe correct answer was: " + correctAnswer;
        }

        SetButtonState(false);

        if (timer.isAnsweringQuestion)
        {
            timer.CancelTimer();
        }

        scoreKeeper.IncrementQuestionsSeen();

        progressBar.value++;
        progressBarFill.enabled = true;

        scoreText.text = "Score: " +
            scoreKeeper.CalculateScore() + "%";
    }


    void DisplayAnswer(int index)
    {
        Image buttonImage;

        if (index == currentQuestion.GetCorrectAnswerIndex())
        {
            questionText.text = "Correct!";
            buttonImage = answerButtons[index].GetComponent<Image>();
            buttonImage.sprite = correctAnswerSprite;
            scoreKeeper.IncrementCorrectAnswers();
        }
        else
        {
            correctAnswerIndex = currentQuestion.GetCorrectAnswerIndex();
            string correctAnswer = currentQuestion.GetAnswer(correctAnswerIndex);
            questionText.text = "Sorry, the correct answer was:\n" + correctAnswer;
            buttonImage = answerButtons[correctAnswerIndex].GetComponent<Image>();
            buttonImage.sprite = correctAnswerSprite;
        }
    }

    void GetNextQuestion()
    {
        if (questions.Count > 0)
        {
            AudioManager.Instance.ResumeMusic();
            SetButtonState(true);
            SetDefaultButtonSprites();
            PickRandomQuestion();
            DisplayQuestion();
            //scoreKeeper.IncrementQuestionsSeen();
            // progressBar.value++ removed — handled in OnAnswerSelected / LateUpdate now
        }
    }

    void DisplayQuestion()
    {
        questionText.text = currentQuestion.GetQuestion();

        for (int i = 0; i < answerButtons.Length; i++)
        {
            TextMeshProUGUI buttonText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = currentQuestion.GetAnswer(i);
        }
    }

    void SetButtonState(bool state)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Button button = answerButtons[i].GetComponent<Button>();
            button.interactable = state;
        }

        skipButton.interactable = state;
    }


    void SetDefaultButtonSprites()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Image buttonImage = answerButtons[i].GetComponent<Image>();
            buttonImage.sprite = defaultAnswerSprite;
        }
    }
}





