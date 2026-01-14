namespace BreakoutRe

open System
open Avalonia
open Avalonia.Controls
open Avalonia.Controls.Shapes
open Avalonia.Input
open Avalonia.Markup.Xaml
open Avalonia.Media
open Avalonia.Threading

type MainWindow () as this =
    inherit Window ()

    let paddleWidth = 110.0
    let paddleHeight = 12.0
    let paddleSpeed = 7.0
    let ballSize = 12.0
    let paddleHitPadding = 8.0
    let brickRows = 5
    let brickCols = 10
    let brickGap = 6.0
    let brickTop = 20.0
    let brickHeight = 20.0
    let brickPadding = 20.0

    let timer = DispatcherTimer()
    let bricks = ResizeArray<Rectangle>()
    let paddle = Rectangle()
    let ball = Ellipse()
    let paddleActiveBrush = SolidColorBrush(Color.Parse("#7bd7ff"))
    let paddleInactiveBrush = SolidColorBrush(Color.Parse("#7bd7ff"), 0.35)

    let mutable gameCanvas : Canvas = null
    let mutable statusText : TextBlock = null

    let mutable moveLeft = false
    let mutable moveRight = false
    let mutable moveUp = false
    let mutable moveDown = false
    let mutable score = 0
    let mutable lives = 3
    let mutable isGameOver = false

    let mutable paddleX = 0.0
    let mutable paddleY = 0.0
    let mutable ballX = 0.0
    let mutable ballY = 0.0
    let mutable ballVelX = 3.5
    let mutable ballVelY = -4.5
    let mutable paddleBounceUntil = DateTime.MinValue

    let getLeft (control: Control) =
        let value = Canvas.GetLeft(control)
        if Double.IsNaN(value) then 0.0 else value

    let getTop (control: Control) =
        let value = Canvas.GetTop(control)
        if Double.IsNaN(value) then 0.0 else value

    let updateStatusText () =
        if statusText <> null then
            if isGameOver then
                if lives <= 0 then
                    statusText.Text <- "Game Over - Press R to restart"
                else
                    statusText.Text <- "You Win! - Press R to restart"
            else
                statusText.Text <- sprintf "Score: %d   Lives: %d   [Left/Right] Move  [R] Restart" score lives

    let updatePaddle () =
        Canvas.SetLeft(paddle, paddleX)
        Canvas.SetTop(paddle, paddleY)

    let updateBall () =
        Canvas.SetLeft(ball, ballX)
        Canvas.SetTop(ball, ballY)

    let resetBall () =
        ballX <- paddleX + (paddleWidth - ballSize) / 2.0
        ballY <- paddleY - ballSize - 2.0
        ballVelX <- 3.5
        ballVelY <- -4.5
        paddleBounceUntil <- DateTime.MinValue
        updateBall()

    let layoutForSize () =
        let width = gameCanvas.Bounds.Width
        let height = gameCanvas.Bounds.Height
        paddleY <- height - 30.0
        paddleX <- (width - paddleWidth) / 2.0
        updatePaddle()
        resetBall()

    let createBricks () =
        bricks.Clear()
        gameCanvas.Children.Clear()
        gameCanvas.Children.Add(paddle) |> ignore
        gameCanvas.Children.Add(ball) |> ignore

        let width = gameCanvas.Bounds.Width
        let totalGap = brickGap * float (brickCols - 1)
        let available = width - (brickPadding * 2.0) - totalGap
        let brickWidth = max 30.0 (available / float brickCols)

        let colors =
            [| "#ff595e"; "#ff924c"; "#ffca3a"; "#8ac926"; "#1982c4" |]

        for row in 0 .. brickRows - 1 do
            for col in 0 .. brickCols - 1 do
                let brick = Rectangle()
                brick.Width <- brickWidth
                brick.Height <- brickHeight
                brick.Fill <- SolidColorBrush(Color.Parse(colors.[row % colors.Length]))
                brick.RadiusX <- 4.0
                brick.RadiusY <- 4.0
                let left = brickPadding + float col * (brickWidth + brickGap)
                let top = brickTop + float row * (brickHeight + brickGap)
                Canvas.SetLeft(brick, left)
                Canvas.SetTop(brick, top)
                bricks.Add(brick)
                gameCanvas.Children.Add(brick) |> ignore

    let resetGame () =
        score <- 0
        lives <- 3
        isGameOver <- false
        createBricks()
        layoutForSize()
        updateStatusText()
        if not timer.IsEnabled then
            timer.Start()

    let handleKeyDown (args: KeyEventArgs) =
        match args.Key with
        | Key.Left
        | Key.A ->
            moveLeft <- true
            args.Handled <- true
        | Key.Right
        | Key.D ->
            moveRight <- true
            args.Handled <- true
        | Key.Up
        | Key.W ->
            moveUp <- true
            args.Handled <- true
        | Key.Down
        | Key.S ->
            moveDown <- true
            args.Handled <- true
        | Key.R ->
            resetGame()
            args.Handled <- true
        | _ -> ()

    let handleKeyUp (args: KeyEventArgs) =
        match args.Key with
        | Key.Left
        | Key.A ->
            moveLeft <- false
            args.Handled <- true
        | Key.Right
        | Key.D ->
            moveRight <- false
            args.Handled <- true
        | Key.Up
        | Key.W ->
            moveUp <- false
            args.Handled <- true
        | Key.Down
        | Key.S ->
            moveDown <- false
            args.Handled <- true
        | _ -> ()

    let tick (_: EventArgs) =
        if isGameOver then
            ()
        else
            let width = gameCanvas.Bounds.Width
            let height = gameCanvas.Bounds.Height

            if moveLeft then paddleX <- paddleX - paddleSpeed
            if moveRight then paddleX <- paddleX + paddleSpeed
            if moveUp then paddleY <- paddleY - paddleSpeed
            if moveDown then paddleY <- paddleY + paddleSpeed
            if paddleX < 0.0 then paddleX <- 0.0
            if paddleX > width - paddleWidth then paddleX <- width - paddleWidth
            if paddleY < 0.0 then paddleY <- 0.0
            if paddleY > height - paddleHeight then paddleY <- height - paddleHeight
            updatePaddle()

            ballX <- ballX + ballVelX
            ballY <- ballY + ballVelY

            if ballX <= 0.0 then
                ballX <- 0.0
                ballVelX <- -ballVelX
            if ballX + ballSize >= width then
                ballX <- width - ballSize
                ballVelX <- -ballVelX
            if ballY <= 0.0 then
                ballY <- 0.0
                ballVelY <- -ballVelY

            let ballRect = Rect(ballX, ballY, ballSize, ballSize)
            let paddleRect =
                Rect(paddleX - paddleHitPadding,
                     paddleY - paddleHitPadding,
                     paddleWidth + (paddleHitPadding * 2.0),
                     paddleHeight + (paddleHitPadding * 2.0))
            let now = DateTime.UtcNow
            let canBounce = now <= paddleBounceUntil
            paddle.Fill <- if canBounce then paddleActiveBrush else paddleInactiveBrush

            if canBounce && ballVelY > 0.0 && ballRect.Intersects(paddleRect) then
                ballY <- paddleY - ballSize - 0.1
                let ballCenter = ballX + ballSize / 2.0
                let paddleCenter = paddleX + paddleWidth / 2.0
                let offset = (ballCenter - paddleCenter) / (paddleWidth / 2.0)
                ballVelX <- offset * 5.5
                ballVelY <- -abs ballVelY

            let mutable hitBrick = false
            for brick in bricks do
                if not hitBrick && brick.IsVisible then
                    let bx = getLeft brick
                    let by = getTop brick
                    let rect = Rect(bx, by, brick.Width, brick.Height)
                    if ballRect.Intersects(rect) then
                        brick.IsVisible <- false
                        score <- score + 10
                        ballVelY <- -ballVelY
                        hitBrick <- true

            if bricks |> Seq.forall (fun b -> not b.IsVisible) then
                isGameOver <- true
                timer.Stop()

            if ballY > height then
                lives <- lives - 1
                if lives <= 0 then
                    isGameOver <- true
                    timer.Stop()
                else
                    resetBall()

            updateBall()
            updateStatusText()

    let handlePointerMove (args: PointerEventArgs) =
        if isGameOver then
            ()
        else
            let point = args.GetPosition(gameCanvas)
            paddleX <- point.X - paddleWidth / 2.0
            paddleY <- point.Y - paddleHeight / 2.0
            let width = gameCanvas.Bounds.Width
            let height = gameCanvas.Bounds.Height
            if paddleX < 0.0 then paddleX <- 0.0
            if paddleX > width - paddleWidth then paddleX <- width - paddleWidth
            if paddleY < 0.0 then paddleY <- 0.0
            if paddleY > height - paddleHeight then paddleY <- height - paddleHeight
            updatePaddle()

    let handlePointerPressed (_: PointerPressedEventArgs) =
        paddleBounceUntil <- DateTime.UtcNow.AddMilliseconds(120.0)

    do
        this.InitializeComponent()

        paddle.Width <- paddleWidth
        paddle.Height <- paddleHeight
        paddle.Fill <- paddleInactiveBrush
        paddle.RadiusX <- 4.0
        paddle.RadiusY <- 4.0

        ball.Width <- ballSize
        ball.Height <- ballSize
        ball.Fill <- SolidColorBrush(Color.Parse("#ffd166"))

        timer.Interval <- TimeSpan.FromMilliseconds(16.0)
        timer.Tick.Add(tick)

        this.KeyDown.Add(handleKeyDown)
        this.KeyUp.Add(handleKeyUp)
        this.PointerPressed.Add(fun _ -> this.Focus() |> ignore)

        this.Opened.Add(fun _ ->
            gameCanvas <- this.FindControl<Canvas>("GameCanvas")
            statusText <- this.FindControl<TextBlock>("StatusText")
            if gameCanvas <> null then
                gameCanvas.PointerMoved.Add(handlePointerMove)
                gameCanvas.PointerPressed.Add(handlePointerPressed)
                gameCanvas.SizeChanged.Add(fun _ -> resetGame())
                resetGame()
                updateStatusText()
            this.Focus() |> ignore)

    member private this.InitializeComponent() =
#if DEBUG
        this.AttachDevTools()
#endif
        AvaloniaXamlLoader.Load(this)
