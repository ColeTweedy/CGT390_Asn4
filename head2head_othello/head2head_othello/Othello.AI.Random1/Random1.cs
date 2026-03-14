using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Othello.Contract;
using Othello.Engine;

namespace Othello.AI.Random;

public class ColeAI : IOthelloAI
{
    public string Name => "Cole AI 1";

    public async Task<Move?> GetMoveAsync(BoardState board, DiscColor yourColor, CancellationToken ct)
    {
        await Task.Delay(new System.Random().Next(100, 1000), ct);

        var validMoves = GetValidMoves(board, yourColor);
        if (validMoves.Count == 0) return null;

        
        int bestScore = int.MinValue;
        int bestSpot = 0;
        for(int i = 0; i < validMoves.Count; i++) 
        {
            int temp = MiniMax(validMoves[i], 3, true, board, yourColor, int.MinValue, int.MaxValue);
            if (temp > bestScore)
            {
                bestScore = temp;
                bestSpot = i;
            }
        }
        

        return validMoves[bestSpot];
    }

    private List<Move> GetValidMoves(BoardState board, DiscColor color)
    {
        var moves = new List<Move>();
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                if (IsValidMove(board, new Move(r, c), color))
                {
                    moves.Add(new Move(r, c));
                }
            }
        }
        return moves;
    }

    private bool IsValidMove(BoardState board, Move move, DiscColor color)
    {
        if (board.Grid[move.Row, move.Column] != DiscColor.None) return false;

        int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
        int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };
        DiscColor opponent = color == DiscColor.Black ? DiscColor.White : DiscColor.Black;

        for (int i = 0; i < 8; i++)
        {
            int r = move.Row + dr[i];
            int c = move.Column + dc[i];
            int count = 0;

            while (r >= 0 && r < 8 && c >= 0 && c < 8 && board.Grid[r, c] == opponent)
            {
                r += dr[i];
                c += dc[i];
                count++;
            }

            if (r >= 0 && r < 8 && c >= 0 && c < 8 && board.Grid[r, c] == color && count > 0)
            {
                return true;
            }
        }
        return false;
    }

    //MY STUFF-----------------------------------------------------------------------------------------------------

    //minimax algorithm to return the best move for the current player
    private int MiniMax(Move position, int depth, bool maximizingPlayer, BoardState board, DiscColor currentColor, int alpha, int beta)
    {
        //end of recursion
        if (depth == 0)
        {
            return Evaluate(board, currentColor);
        }

        //check next level of recursion
        List<Move> moves;
        BoardState newBoard;

        int newAlpha = alpha;
        int newBeta = beta;

        if (maximizingPlayer)
        {
            moves = GetValidMoves(board, currentColor);
            int maxEval = int.MinValue;
            int eval;

            //loop through all possible moves for player
            for (int i = 0; i < moves.Count(); i++) 
            {
                newBoard = getNewBoardState(board, moves[i], currentColor);
                eval = MiniMax(moves[i], depth - 1, false, newBoard, currentColor, newAlpha, newBeta);
                maxEval = Math.Max(maxEval, eval);

                newAlpha = Math.Max(newAlpha, eval);
                if (newBeta <= newAlpha)
                {
                    break; // beta cut-off
                }
            }
            return maxEval;

        }
        else
        {
            DiscColor oponentColor = currentColor == DiscColor.Black ? DiscColor.White : DiscColor.Black;
            moves = GetValidMoves(board, oponentColor);
            int minEval = int.MaxValue;
            int eval;

            //loop through all possible moves for player
            for (int i = 0; i < moves.Count(); i++)
            {
                newBoard = getNewBoardState(board, moves[i], oponentColor);
                eval = MiniMax(moves[i], depth - 1, true, newBoard, oponentColor, newAlpha, newBeta);
                minEval = Math.Min(minEval, eval);

                newBeta = Math.Min(newBeta, eval);
                if (newBeta <= newAlpha)
                {
                    break; // alpha cut-off
                }
            }
            return minEval;
        }
    }

    //evaluate the position and return a score
    private int Evaluate(BoardState board, DiscColor myColor)
    {
        int score = 0;
        DiscColor opponentColor = myColor == DiscColor.Black ? DiscColor.White : DiscColor.Black;

       for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                if (board.Grid[i, j] == myColor) score++;
                else if (board.Grid[i, j] == opponentColor) score--;
            }
        }

        return score;
    }

    //update the board state by applying the move and flipping the discs
    private BoardState getNewBoardState(BoardState board, Move move, DiscColor color)
    {
        BoardState newBoard = board.Clone();

        var flippable = GetDiscsFlippable(newBoard, move, color);
        if (flippable.Count == 0) throw new InvalidOperationException("Invalid move");

        newBoard.Grid[move.Row, move.Column] = color;
        foreach (var disc in flippable)
        {
            newBoard.Grid[disc.Row, disc.Column] = color;
        }
        return newBoard;
    }

    //get the list of discs that can be flipped by the move
    private List<Move> GetDiscsFlippable(BoardState board, Move move, DiscColor color)
    {
        var flippable = new List<Move>();
        int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
        int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

        DiscColor opponent = color == DiscColor.Black ? DiscColor.White : DiscColor.Black;

        for (int i = 0; i < 8; i++)
        {
            var path = new List<Move>();
            int r = move.Row + dr[i];
            int c = move.Column + dc[i];

            while (r >= 0 && r < 8 && c >= 0 && c < 8 && board.Grid[r, c] == opponent)
            {
                path.Add(new Move(r, c));
                r += dr[i];
                c += dc[i];
            }

            if (r >= 0 && r < 8 && c >= 0 && c < 8 && board.Grid[r, c] == color && path.Count > 0)
            {
                flippable.AddRange(path);
            }
        }

        return flippable;
    }
}
