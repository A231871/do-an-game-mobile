using GameApp.Core.Dtos;
using GameApp.Services.Interfaces;

namespace GameApp.Services.Implementations
{
    public class CaroService : ICaroService
    {
        private const int BOARD_SIZE = 15;
        private Dictionary<string, CaroGameState> _games;
        private readonly Random _random;

        public CaroService()
        {
            _games = new Dictionary<string, CaroGameState>();
            _random = new Random();
        }

        private class CaroGameState
        {
            public char[,] Board { get; set; } = new char[BOARD_SIZE, BOARD_SIZE];
            public string Difficulty { get; set; } = "easy";
            public bool IsGameOver { get; set; }
            public char? Winner { get; set; }
            public char CurrentPlayer { get; set; } = 'X';
            public List<CaroMoveDto> MoveHistory { get; set; } = new List<CaroMoveDto>();
        }

        private void InitializeBoard(char[,] board)
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    board[i, j] = ' ';
                }
            }
        }

        private string GenerateGameId()
        {
            return Guid.NewGuid().ToString();
        }

        public CaroGameDto StartNewGame(string difficulty)
        {
            var gameId = GenerateGameId();
            var gameState = new CaroGameState
            {
                Difficulty = difficulty.ToLower()
            };

            InitializeBoard(gameState.Board);
            _games[gameId] = gameState;

            return new CaroGameDto
            {
                GameId = gameId,
                Board = ConvertBoardToStringArray(gameState.Board),
                Difficulty = difficulty.ToLower(),
                IsGameOver = false,
                Winner = null,
                CurrentPlayer = 'X',
                Message = "Game started! Your turn (X).",
                MoveHistory = new List<CaroMoveDto>(),
                Success = true
            };
        }

        public CaroGameDto MakeMove(CaroMoveDto move)
        {
            if (string.IsNullOrEmpty(move.GameId) || !_games.ContainsKey(move.GameId))
            {
                return new CaroGameDto
                {
                    Message = "Game not found! Please start a new game.",
                    Success = false
                };
            }

            var gameState = _games[move.GameId];

            if (gameState.IsGameOver)
            {
                return new CaroGameDto
                {
                    GameId = move.GameId,
                    Board = ConvertBoardToStringArray(gameState.Board),
                    Difficulty = gameState.Difficulty,
                    IsGameOver = true,
                    Winner = gameState.Winner,
                    CurrentPlayer = gameState.CurrentPlayer,
                    Message = "Game is already over! Start a new game.",
                    MoveHistory = gameState.MoveHistory,
                    Success = false
                };
            }

            if (move.Row < 0 || move.Row >= BOARD_SIZE || move.Col < 0 || move.Col >= BOARD_SIZE)
            {
                return new CaroGameDto
                {
                    GameId = move.GameId,
                    Board = ConvertBoardToStringArray(gameState.Board),
                    Difficulty = gameState.Difficulty,
                    IsGameOver = false,
                    CurrentPlayer = gameState.CurrentPlayer,
                    Message = "Invalid move! Position out of bounds.",
                    MoveHistory = gameState.MoveHistory,
                    Success = false
                };
            }

            if (gameState.Board[move.Row, move.Col] != ' ')
            {
                return new CaroGameDto
                {
                    GameId = move.GameId,
                    Board = ConvertBoardToStringArray(gameState.Board),
                    Difficulty = gameState.Difficulty,
                    IsGameOver = false,
                    CurrentPlayer = gameState.CurrentPlayer,
                    Message = "Invalid move! Position already taken.",
                    MoveHistory = gameState.MoveHistory,
                    Success = false
                };
            }

            try
            {
                // Human move (X)
                gameState.Board[move.Row, move.Col] = 'X';
                gameState.MoveHistory.Add(new CaroMoveDto
                {
                    GameId = move.GameId,
                    Row = move.Row,
                    Col = move.Col
                });

                // Check if human wins
                if (CheckWin(gameState.Board, 'X'))
                {
                    gameState.IsGameOver = true;
                    gameState.Winner = 'X';
                    return new CaroGameDto
                    {
                        GameId = move.GameId,
                        Board = ConvertBoardToStringArray(gameState.Board),
                        Difficulty = gameState.Difficulty,
                        IsGameOver = true,
                        Winner = 'X',
                        CurrentPlayer = 'X',
                        Message = "Congratulations! You won!",
                        MoveHistory = gameState.MoveHistory,
                        Success = true
                    };
                }

                // Check for draw
                if (IsBoardFull(gameState.Board))
                {
                    gameState.IsGameOver = true;
                    return new CaroGameDto
                    {
                        GameId = move.GameId,
                        Board = ConvertBoardToStringArray(gameState.Board),
                        Difficulty = gameState.Difficulty,
                        IsGameOver = true,
                        Winner = null,
                        CurrentPlayer = 'X',
                        Message = "Game ended in a draw!",
                        MoveHistory = gameState.MoveHistory,
                        Success = true
                    };
                }

                // AI move (O)
                var aiMove = GetAIMove(gameState.Board, gameState.Difficulty);
                if (aiMove != null)
                {
                    gameState.Board[aiMove.Row, aiMove.Col] = 'O';
                    gameState.MoveHistory.Add(new CaroMoveDto
                    {
                        GameId = move.GameId,
                        Row = aiMove.Row,
                        Col = aiMove.Col
                    });

                    // Check if AI wins
                    if (CheckWin(gameState.Board, 'O'))
                    {
                        gameState.IsGameOver = true;
                        gameState.Winner = 'O';
                        return new CaroGameDto
                        {
                            GameId = move.GameId,
                            Board = ConvertBoardToStringArray(gameState.Board),
                            Difficulty = gameState.Difficulty,
                            IsGameOver = true,
                            Winner = 'O',
                            CurrentPlayer = 'O',
                            Message = "AI won! Better luck next time.",
                            MoveHistory = gameState.MoveHistory,
                            Success = true
                        };
                    }

                    // Check for draw after AI move
                    if (IsBoardFull(gameState.Board))
                    {
                        gameState.IsGameOver = true;
                        return new CaroGameDto
                        {
                            GameId = move.GameId,
                            Board = ConvertBoardToStringArray(gameState.Board),
                            Difficulty = gameState.Difficulty,
                            IsGameOver = true,
                            Winner = null,
                            CurrentPlayer = 'O',
                            Message = "Game ended in a draw!",
                            MoveHistory = gameState.MoveHistory,
                            Success = true
                        };
                    }
                }

                return new CaroGameDto
                {
                    GameId = move.GameId,
                    Board = ConvertBoardToStringArray(gameState.Board),
                    Difficulty = gameState.Difficulty,
                    IsGameOver = false,
                    CurrentPlayer = 'X',
                    Message = "AI made its move. Your turn!",
                    MoveHistory = gameState.MoveHistory,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing move: {ex}");
                return new CaroGameDto
                {
                    GameId = move.GameId,
                    Board = ConvertBoardToStringArray(gameState.Board),
                    Difficulty = gameState.Difficulty,
                    IsGameOver = false,
                    CurrentPlayer = gameState.CurrentPlayer,
                    Message = "An error occurred while processing your move.",
                    MoveHistory = gameState.MoveHistory,
                    Success = false
                };
            }
        }

        // ========== AI STRATEGY METHODS ==========

        private CaroMoveDto GetAIMove(char[,] board, string difficulty)
        {
            return difficulty.ToLower() switch
            {
                "easy" => GetEasyAIMove(board),
                "medium" => GetMediumAIMove(board),
                "hard" => GetHardAIMove(board),
                _ => GetEasyAIMove(board)
            };
        }

        // EASY: Random moves with slight preference for center
        private CaroMoveDto GetEasyAIMove(char[,] board)
        {
            var emptyCells = new List<CaroMoveDto>();
            var goodMoves = new List<CaroMoveDto>();
            var decentMoves = new List<CaroMoveDto>();

            // Collect all empty cells
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == ' ')
                    {
                        var move = new CaroMoveDto { Row = i, Col = j };
                        emptyCells.Add(move);

                        // Evaluate move quality for easy AI
                        int moveScore = EvaluateEasyMove(board, i, j);
                        if (moveScore >= 100)
                            goodMoves.Add(move);
                        else if (moveScore >= 50)
                            decentMoves.Add(move);
                    }
                }
            }

            if (emptyCells.Count == 0) return null;

            // Easy AI behavior:
            // 40% chance to make a good move (block immediate threats or take wins)
            // 30% chance to make a decent move (play near existing pieces)
            // 30% chance to make a random move

            int decision = _random.Next(100);

            if (decision < 40 && goodMoves.Count > 0)
            {
                // Make a good strategic move
                return goodMoves[_random.Next(goodMoves.Count)];
            }
            else if (decision < 70 && decentMoves.Count > 0)
            {
                // Make a decent move near existing pieces
                return decentMoves[_random.Next(decentMoves.Count)];
            }
            else
            {
                // Make a random move (beginner mistake)
                return emptyCells[_random.Next(emptyCells.Count)];
            }
        }
        private int EvaluateEasyMove(char[,] board, int row, int col)
        {
            int score = 0;

            // Check if this move would win for AI
            board[row, col] = 'O';
            if (CheckWinAtPosition(board, row, col, 'O'))
                score += 1000;
            board[row, col] = ' ';

            // Check if this blocks opponent's win
            board[row, col] = 'X';
            if (CheckWinAtPosition(board, row, col, 'X'))
                score += 500;
            board[row, col] = ' ';

            // Check if near existing pieces (good for beginners)
            if (HasNearbyPiece(board, row, col, 1))
                score += 50;

            // Prefer center area
            int centerDist = Math.Abs(row - BOARD_SIZE / 2) + Math.Abs(col - BOARD_SIZE / 2);
            if (centerDist <= 3)
                score += 30;

            return score;
        }
        private bool CheckWinAtPosition(char[,] board, int row, int col, char player)
        {
            int[] dx = { 1, 0, 1, 1 };
            int[] dy = { 0, 1, 1, -1 };

            for (int dir = 0; dir < 4; dir++)
            {
                int count = 1;

                // Check forward
                for (int i = 1; i < 5; i++)
                {
                    int newRow = row + dx[dir] * i;
                    int newCol = col + dy[dir] * i;
                    if (!IsValidPosition(newRow, newCol) || board[newRow, newCol] != player)
                        break;
                    count++;
                }

                // Check backward
                for (int i = 1; i < 5; i++)
                {
                    int newRow = row - dx[dir] * i;
                    int newCol = col - dy[dir] * i;
                    if (!IsValidPosition(newRow, newCol) || board[newRow, newCol] != player)
                        break;
                    count++;
                }

                if (count >= 5) return true;
            }

            return false;
        }
        // MEDIUM: Defensive + basic offensive strategy
        private CaroMoveDto GetMediumAIMove(char[,] board)
        {
            // 1. Win if possible (priority 1)
            var winMove = FindImmediateWinOrBlock(board, 'O', 5);
            if (winMove != null) return winMove;

            // 2. Block opponent's winning move (priority 2)
            var blockWin = FindImmediateWinOrBlock(board, 'X', 5);
            if (blockWin != null) return blockWin;

            // 3. Create open four (priority 3)
            var openFour = FindPatternMove(board, 'O', 4, true);
            if (openFour != null) return openFour;

            // 4. Block opponent's open four (priority 4)
            var blockOpenFour = FindPatternMove(board, 'X', 4, true);
            if (blockOpenFour != null) return blockOpenFour;

            // 5. Create or extend three (priority 5)
            var three = FindPatternMove(board, 'O', 3, false);
            if (three != null) return three;

            // 6. Block opponent's three (priority 6)
            var blockThree = FindPatternMove(board, 'X', 3, false);
            if (blockThree != null) return blockThree;

            // 7. Strategic positioning near existing pieces
            var strategic = GetStrategicMove(board);
            if (strategic != null) return strategic;

            // 8. Fallback to easy move
            return GetEasyAIMove(board);
        }

        // HARD: Advanced Minimax with alpha-beta pruning
        private CaroMoveDto GetHardAIMove(char[,] board)
        {
            // 1. Must win immediately if possible
            var winMove = FindImmediateWinOrBlock(board, 'O', 5);
            if (winMove != null) return winMove;

            // 2. Must block opponent's winning move
            var blockWin = FindImmediateWinOrBlock(board, 'X', 5);
            if (blockWin != null) return blockWin;

            // 3. Use Minimax for strategic play
            var bestMove = MinimaxSearch(board, 3); // depth 3 for balance
            if (bestMove != null) return bestMove;

            // 4. Fallback to medium strategy
            return GetMediumAIMove(board);
        }

        // ========== PATTERN DETECTION ==========

        // Find immediate win or block for a specific pattern length
        private CaroMoveDto FindImmediateWinOrBlock(char[,] board, char player, int length)
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == ' ')
                    {
                        board[i, j] = player;
                        bool wins = CheckWin(board, player);
                        board[i, j] = ' ';

                        if (wins) return new CaroMoveDto { Row = i, Col = j };
                    }
                }
            }
            return null;
        }

        // Find moves that create or extend patterns
        private CaroMoveDto FindPatternMove(char[,] board, char player, int targetLength, bool requireOpen)
        {
            var candidates = new List<(CaroMoveDto move, int score)>();

            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == ' ')
                    {
                        int score = EvaluatePosition(board, i, j, player, targetLength, requireOpen);
                        if (score > 0)
                        {
                            candidates.Add((new CaroMoveDto { Row = i, Col = j }, score));
                        }
                    }
                }
            }

            if (candidates.Count == 0) return null;

            // Return highest scoring move
            var best = candidates.OrderByDescending(c => c.score).First();
            return best.move;
        }

        // Evaluate a position for pattern potential
        private int EvaluatePosition(char[,] board, int row, int col, char player, int targetLength, bool requireOpen)
        {
            int score = 0;
            int[] dx = { 1, 0, 1, 1 }; // horizontal, vertical, diagonal \, diagonal /
            int[] dy = { 0, 1, 1, -1 };

            for (int dir = 0; dir < 4; dir++)
            {
                int count = 1; // count the current position
                int openEnds = 0;

                // Check forward direction
                int forwardEmpty = 0;
                for (int step = 1; step <= 4; step++)
                {
                    int newRow = row + dx[dir] * step;
                    int newCol = col + dy[dir] * step;

                    if (!IsValidPosition(newRow, newCol)) break;

                    if (board[newRow, newCol] == player)
                    {
                        count++;
                    }
                    else if (board[newRow, newCol] == ' ')
                    {
                        forwardEmpty++;
                        if (forwardEmpty == 1) openEnds++;
                        break;
                    }
                    else break; // opponent piece
                }

                // Check backward direction
                int backwardEmpty = 0;
                for (int step = 1; step <= 4; step++)
                {
                    int newRow = row - dx[dir] * step;
                    int newCol = col - dy[dir] * step;

                    if (!IsValidPosition(newRow, newCol)) break;

                    if (board[newRow, newCol] == player)
                    {
                        count++;
                    }
                    else if (board[newRow, newCol] == ' ')
                    {
                        backwardEmpty++;
                        if (backwardEmpty == 1) openEnds++;
                        break;
                    }
                    else break; // opponent piece
                }

                // Score based on pattern
                if (count >= targetLength)
                {
                    if (requireOpen && openEnds == 2)
                        score += 100;
                    else if (!requireOpen && openEnds >= 1)
                        score += 50;
                }
            }

            return score;
        }

        // ========== MINIMAX ALGORITHM ==========

        private CaroMoveDto MinimaxSearch(char[,] board, int maxDepth)
        {
            var possibleMoves = GetSmartPossibleMoves(board);
            if (possibleMoves.Count == 0) return null;

            CaroMoveDto bestMove = null;
            int bestScore = int.MinValue;

            foreach (var move in possibleMoves)
            {
                board[move.Row, move.Col] = 'O';
                int score = Minimax(board, maxDepth - 1, int.MinValue, int.MaxValue, false);
                board[move.Row, move.Col] = ' ';

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        private int Minimax(char[,] board, int depth, int alpha, int beta, bool isMaximizing)
        {
            // Terminal conditions
            if (CheckWin(board, 'O')) return 10000 + depth;
            if (CheckWin(board, 'X')) return -10000 - depth;
            if (depth == 0 || IsBoardFull(board)) return EvaluateBoard(board);

            var moves = GetSmartPossibleMoves(board);
            if (moves.Count == 0) return EvaluateBoard(board);

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                foreach (var move in moves)
                {
                    board[move.Row, move.Col] = 'O';
                    int eval = Minimax(board, depth - 1, alpha, beta, false);
                    board[move.Row, move.Col] = ' ';

                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha) break; // Beta cutoff
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var move in moves)
                {
                    board[move.Row, move.Col] = 'X';
                    int eval = Minimax(board, depth - 1, alpha, beta, true);
                    board[move.Row, move.Col] = ' ';

                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha) break; // Alpha cutoff
                }
                return minEval;
            }
        }

        // ========== BOARD EVALUATION ==========

        private int EvaluateBoard(char[,] board)
        {
            int score = 0;

            // Evaluate all positions
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] != ' ')
                    {
                        score += EvaluateAllDirections(board, i, j);
                    }
                }
            }

            return score;
        }

        private int EvaluateAllDirections(char[,] board, int row, int col)
        {
            int score = 0;
            char player = board[row, col];
            int[] dx = { 1, 0, 1, 1 };
            int[] dy = { 0, 1, 1, -1 };

            for (int dir = 0; dir < 4; dir++)
            {
                int count = 1;
                int openEnds = 0;
                int blocks = 0;

                // Check forward
                for (int step = 1; step < 5; step++)
                {
                    int newRow = row + dx[dir] * step;
                    int newCol = col + dy[dir] * step;

                    if (!IsValidPosition(newRow, newCol))
                    {
                        blocks++;
                        break;
                    }

                    if (board[newRow, newCol] == player) count++;
                    else if (board[newRow, newCol] == ' ')
                    {
                        openEnds++;
                        break;
                    }
                    else
                    {
                        blocks++;
                        break;
                    }
                }

                // Check backward
                for (int step = 1; step < 5; step++)
                {
                    int newRow = row - dx[dir] * step;
                    int newCol = col - dy[dir] * step;

                    if (!IsValidPosition(newRow, newCol))
                    {
                        blocks++;
                        break;
                    }

                    if (board[newRow, newCol] == player) count++;
                    else if (board[newRow, newCol] == ' ')
                    {
                        openEnds++;
                        break;
                    }
                    else
                    {
                        blocks++;
                        break;
                    }
                }

                // Calculate score for this direction
                int dirScore = 0;
                if (blocks < 2) // Not completely blocked
                {
                    switch (count)
                    {
                        case 5: dirScore = 100000; break;
                        case 4: dirScore = openEnds == 2 ? 10000 : 1000; break;
                        case 3: dirScore = openEnds == 2 ? 1000 : 100; break;
                        case 2: dirScore = openEnds == 2 ? 100 : 10; break;
                        case 1: dirScore = 1; break;
                    }
                }

                score += player == 'O' ? dirScore : -dirScore;
            }

            return score;
        }

        // ========== UTILITY METHODS ==========

        private List<CaroMoveDto> GetSmartPossibleMoves(char[,] board)
        {
            var moves = new List<CaroMoveDto>();

            // First, check if board is empty
            bool isEmpty = true;
            for (int i = 0; i < BOARD_SIZE && isEmpty; i++)
            {
                for (int j = 0; j < BOARD_SIZE && isEmpty; j++)
                {
                    if (board[i, j] != ' ') isEmpty = false;
                }
            }

            // If empty, start near center
            if (isEmpty)
            {
                int center = BOARD_SIZE / 2;
                moves.Add(new CaroMoveDto { Row = center, Col = center });
                return moves;
            }

            // Only consider positions near existing pieces (within 2 cells)
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == ' ' && HasNearbyPiece(board, i, j, 2))
                    {
                        moves.Add(new CaroMoveDto { Row = i, Col = j });
                    }
                }
            }

            return moves;
        }

        private bool HasNearbyPiece(char[,] board, int row, int col, int distance)
        {
            for (int i = Math.Max(0, row - distance); i <= Math.Min(BOARD_SIZE - 1, row + distance); i++)
            {
                for (int j = Math.Max(0, col - distance); j <= Math.Min(BOARD_SIZE - 1, col + distance); j++)
                {
                    if (board[i, j] != ' ') return true;
                }
            }
            return false;
        }

        private CaroMoveDto GetStrategicMove(char[,] board)
        {
            int center = BOARD_SIZE / 2;
            var strategicMoves = new List<CaroMoveDto>();

            // Prioritize positions near center and existing pieces
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == ' ' && HasNearbyPiece(board, i, j, 1))
                    {
                        // Calculate distance from center (prefer closer to center)
                        int distFromCenter = Math.Abs(i - center) + Math.Abs(j - center);
                        if (distFromCenter <= 6)
                        {
                            strategicMoves.Add(new CaroMoveDto { Row = i, Col = j });
                        }
                    }
                }
            }

            return strategicMoves.Count > 0
                ? strategicMoves[_random.Next(strategicMoves.Count)]
                : null;
        }

        private bool IsValidPosition(int row, int col)
        {
            return row >= 0 && row < BOARD_SIZE && col >= 0 && col < BOARD_SIZE;
        }

        // ========== WIN CHECKING ==========

        private bool CheckWin(char[,] board, char player)
        {
            int[] dx = { 1, 0, 1, 1 }; // horizontal, vertical, diagonal \, diagonal /
            int[] dy = { 0, 1, 1, -1 };

            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == player)
                    {
                        for (int dir = 0; dir < 4; dir++)
                        {
                            bool hasWin = true;
                            for (int k = 0; k < 5; k++)
                            {
                                int newRow = i + dx[dir] * k;
                                int newCol = j + dy[dir] * k;

                                if (!IsValidPosition(newRow, newCol) || board[newRow, newCol] != player)
                                {
                                    hasWin = false;
                                    break;
                                }
                            }
                            if (hasWin) return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool IsBoardFull(char[,] board)
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == ' ') return false;
                }
            }
            return true;
        }

        private string[] ConvertBoardToStringArray(char[,] board)
        {
            var result = new string[BOARD_SIZE];
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                var row = "";
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    row += board[i, j];
                }
                result[i] = row;
            }
            return result;
        }
    }
}