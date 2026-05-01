using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MemoryGame;

public partial class MainWindow : Window
{
    private List<CardControl> cards = new List<CardControl>();
    private CardControl? firstClicked = null;
    private CardControl? secondClicked = null;
    
    private DispatcherTimer memorizeTimer = new DispatcherTimer();
    private DispatcherTimer gameTimer = new DispatcherTimer();
    
    private int score = 0;
    private int currentBonus = 0;
    private int pairsFound = 0;
    private int timeElapsedSeconds = 0;

    private string assetsPath = "";
    private string backImagePath = "";
    private string backgroundPath = "";
    private string[] frontImagesPaths = new string[10];

    private bool isCheckingMatch = false;
    private string currentPlayerName = "";

    public MainWindow()
    {
        InitializeComponent();
        
        assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");
        if (!Directory.Exists(assetsPath)) 
            assetsPath = Path.Combine(Directory.GetCurrentDirectory(), "assets");

        LoadAssets();

        memorizeTimer.Interval = TimeSpan.FromSeconds(3);
        memorizeTimer.Tick += MemorizeTimer_Tick;

        gameTimer.Interval = TimeSpan.FromSeconds(1);
        gameTimer.Tick += GameTimer_Tick;
    }

    private void LoadAssets()
    {
        try
        {
            backImagePath = Path.Combine(assetsPath, "Memory.jpg");
            backgroundPath = Path.Combine(assetsPath, "background.png");
            
            for (int i = 1; i <= 10; i++)
            {
                frontImagesPaths[i - 1] = Path.Combine(assetsPath, $"memory_{i}.jpg");
            }

            if (File.Exists(backgroundPath))
            {
                ImageBrush bgBrush = new ImageBrush(new BitmapImage(new Uri(backgroundPath, UriKind.Absolute)));
                bgBrush.Stretch = Stretch.UniformToFill;
                RootGrid.Background = bgBrush;
            }

            string logoPath = Path.Combine(assetsPath, "logo.svg");
            if (File.Exists(logoPath))
            {
                WatermarkLogo.Source = new Uri(logoPath, UriKind.Absolute);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar as imagens. Detalhe: " + ex.Message);
        }
    }

    // =====================================
    // NAVEGAÇÃO ENTRE TELAS
    // =====================================

    private void MenuStartBtn_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PlayerNameBox.Text))
        {
            MessageBox.Show("Por favor, digite seu nome antes de jogar!", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        currentPlayerName = PlayerNameBox.Text.Trim();
        
        MenuGrid.Visibility = Visibility.Hidden;
        RankingGrid.Visibility = Visibility.Hidden;
        GameGrid.Visibility = Visibility.Visible;

        StartGame();
    }

    private void MenuRankingBtn_Click(object sender, RoutedEventArgs e)
    {
        ShowRanking();
    }

    private void BackToMenuBtn_Click(object sender, RoutedEventArgs e)
    {
        RankingGrid.Visibility = Visibility.Hidden;
        GameGrid.Visibility = Visibility.Hidden;
        MenuGrid.Visibility = Visibility.Visible;
    }

    private void ShowRanking()
    {
        MenuGrid.Visibility = Visibility.Hidden;
        GameGrid.Visibility = Visibility.Hidden;
        RankingGrid.Visibility = Visibility.Visible;

        RankingList.ItemsSource = LeaderboardManager.GetTopScores();
    }

    // =====================================
    // LÓGICA DO JOGO
    // =====================================

    private void StartGame()
    {
        if (string.IsNullOrEmpty(backImagePath)) return;

        score = 0;
        currentBonus = 0;
        pairsFound = 0;
        timeElapsedSeconds = 0;
        isCheckingMatch = false;
        
        UpdateTimeHUD();
        UpdateHUD();

        CardsGrid.Children.Clear();
        cards.Clear();
        firstClicked = null;
        secondClicked = null;

        List<int> imageIndexes = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            imageIndexes.Add(i);
            imageIndexes.Add(i);
        }

        Random rnd = new Random();
        imageIndexes = imageIndexes.OrderBy(x => rnd.Next()).ToList();

        for (int i = 0; i < 20; i++)
        {
            int imgIndex = imageIndexes[i];
            CardControl card = new CardControl(imgIndex, frontImagesPaths[imgIndex], backImagePath);
            card.MouseLeftButtonUp += Card_Click;
            
            // Mostra a frente no início
            card.Flip(true, instant: true);

            cards.Add(card);
            CardsGrid.Children.Add(card);
        }

        // Inicia contagem de memorização de 3s
        memorizeTimer.Start();
    }

    private void MemorizeTimer_Tick(object? sender, EventArgs e)
    {
        memorizeTimer.Stop();

        foreach (var card in cards)
        {
            card.Flip(false);
        }

        // Começa a contar o tempo real de jogo
        gameTimer.Start();
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        timeElapsedSeconds++;
        UpdateTimeHUD();
    }

    private async void Card_Click(object sender, MouseButtonEventArgs e)
    {
        if (memorizeTimer.IsEnabled || isCheckingMatch || !gameTimer.IsEnabled)
            return;

        CardControl? clickedCard = sender as CardControl;

        if (clickedCard == null || clickedCard.IsMatched || clickedCard == firstClicked || clickedCard.IsFlipping)
            return;

        clickedCard.Flip(true);

        if (firstClicked == null)
        {
            firstClicked = clickedCard;
            return;
        }

        secondClicked = clickedCard;
        isCheckingMatch = true;

        await CheckMatchAsync();
    }

    private async Task CheckMatchAsync()
    {
        if (firstClicked!.ImageId == secondClicked!.ImageId)
        {
            // Acerto
            firstClicked.IsMatched = true;
            secondClicked.IsMatched = true;
            pairsFound++;

            int pointsEarned = 20 + currentBonus;
            score += pointsEarned;
            currentBonus += 10; 
            UpdateHUD();

            await Task.Delay(600);
            firstClicked.FadeOut();
            secondClicked.FadeOut();

            ResetClicks();

            if (pairsFound == 10)
            {
                gameTimer.Stop();
                LeaderboardManager.SaveScore(currentPlayerName, score, timeElapsedSeconds);
                
                MessageBox.Show($"Parabéns {currentPlayerName}! Você concluiu o jogo!\nTempo: {timeElapsedSeconds}s\nPontuação Final: {score}", "Vitória!");
                
                ShowRanking();
            }
        }
        else
        {
            // Erro
            score -= 5;
            currentBonus = 0; 
            UpdateHUD();

            await Task.Delay(1000);
            
            firstClicked.Flip(false);
            secondClicked.Flip(false);

            ResetClicks();
        }
    }

    private void ResetClicks()
    {
        firstClicked = null;
        secondClicked = null;
        isCheckingMatch = false;
    }

    private void UpdateHUD()
    {
        ScoreText.Text = $"Pontuação: {score}";
        BonusText.Text = $"Bônus Atual: +{currentBonus}";
    }

    private void UpdateTimeHUD()
    {
        TimeSpan t = TimeSpan.FromSeconds(timeElapsedSeconds);
        TimeText.Text = $"Tempo: {t.ToString(@"mm\:ss")}";
    }
}

public class CardControl : Grid
{
    public int ImageId { get; private set; }
    public bool IsMatched { get; set; }
    public bool IsFlipping { get; private set; }
    
    private Image frontImage;
    private Image backImage;
    private ScaleTransform scaleTransform;
    
    public CardControl(int imageId, string frontPath, string backPath)
    {
        ImageId = imageId;
        Margin = new Thickness(8);
        Cursor = Cursors.Hand;
        Background = Brushes.Transparent;
        
        scaleTransform = new ScaleTransform(1, 1);
        this.RenderTransform = scaleTransform;
        this.RenderTransformOrigin = new Point(0.5, 0.5);

        var shadow = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 10, ShadowDepth = 3, Opacity = 0.5 };

        frontImage = new Image 
        { 
            Source = new BitmapImage(new Uri(frontPath, UriKind.Absolute)), 
            Stretch = Stretch.UniformToFill,
            Effect = shadow,
            Visibility = Visibility.Hidden
        };
        
        backImage = new Image 
        { 
            Source = new BitmapImage(new Uri(backPath, UriKind.Absolute)), 
            Stretch = Stretch.UniformToFill,
            Effect = shadow
        };
        
        this.Children.Add(frontImage);
        this.Children.Add(backImage);
    }
    
    public void Flip(bool showFront, bool instant = false)
    {
        if (instant)
        {
            frontImage.Visibility = showFront ? Visibility.Visible : Visibility.Hidden;
            backImage.Visibility = showFront ? Visibility.Hidden : Visibility.Visible;
            return;
        }

        IsFlipping = true;
        
        DoubleAnimation shrink = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
        shrink.Completed += (s, e) => 
        {
            frontImage.Visibility = showFront ? Visibility.Visible : Visibility.Hidden;
            backImage.Visibility = showFront ? Visibility.Hidden : Visibility.Visible;
            
            DoubleAnimation expand = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
            expand.Completed += (s2, e2) => { IsFlipping = false; };
            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, expand);
        };
        scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, shrink);
    }
    
    public void FadeOut()
    {
        DoubleAnimation fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(500));
        fade.Completed += (s, e) => { this.Visibility = Visibility.Hidden; };
        this.BeginAnimation(Grid.OpacityProperty, fade);
    }
}
