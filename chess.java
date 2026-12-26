import java.util.Scanner;

class Piece {
    String type;
    String color;

    public Piece(String type, String color) {
        this.type = type;
        this.color = color;
    }
}

public class Chess {
    private Piece[][] board;
    private Scanner scanner;

    public Chess() {
        this.board = new Piece[8][8];
        this.scanner = new Scanner(System.in);
        initializeBoard();
    }

    private void initializeBoard() {
   
        for (int i = 0; i < 8; i++) {
            board[1][i] = new Piece("Pawn", "White");
            board[6][i] = new Piece("Pawn", "Black");
        }

      
        board[0][0] = new Piece("Rook", "White");
        board[0][7] = new Piece("Rook", "White");
        board[7][0] = new Piece("Rook", "Black");
        board[7][7] = new Piece("Rook", "Black");

    
        board[0][1] = new Piece("Knight", "White");
        board[0][6] = new Piece("Knight", "White");
        board[7][1] = new Piece("Knight", "Black");
        board[7][6] = new Piece("Knight", "Black");

       
        board[0][2] = new Piece("Bishop", "White");
        board[0][5] = new Piece("Bishop", "White");
        board[7][2] = new Piece("Bishop", "Black");
        board[7][5] = new Piece("Bishop", "Black");

        board[0][3] = new Piece("Queen", "White");
        board[7][3] = new Piece("Queen", "Black");

      
        board[0][4] = new Piece("King", "White");
        board[7][4] = new Piece("King", "Black");
    }

    public void printBoard() {
        System.out.println("  a b c d e f g h");
        for (int i = 0; i < 8; i++) {
            System.out.print(i + 1 + " ");
            for (int j = 0; j < 8; j++) {
                if (board[i][j] != null) {
                    System.out.print(getPieceSymbol(board[i][j]) + " ");
                } else {
                    System.out.print("- ");
                }
            }
            System.out.println();
        }
    }

    private String getPieceSymbol(Piece piece) {
        switch (piece.type) {
            case "King":
                return piece.color.equals("White") ? "K" : "k";
            case "Queen":
                return piece.color.equals("White") ? "Q" : "q";
            case "Rook":
                return piece.color.equals("White") ? "R" : "r";
            case "Bishop":
                return piece.color.equals("White") ? "B" : "b";
            case "Knight":
                return piece.color.equals("White") ? "N" : "n";
            case "Pawn":
                return piece.color.equals("White") ? "P" : "p";
            default:
                return "";
        }
    }

    public void playGame() {
        while (true) {
            printBoard();
            System.out.print("Enter piece to move (e.g., e2): ");
            String start = scanner.next();
            System.out.print("Enter destination (e.g., e4): ");
            String end = scanner.next();

            int startX = start.charAt(1) - '1';
            int startY = start.charAt(0) - 'a';
            int endX = end.charAt(1) - '1';
            int endY = end.charAt(0) - 'a';

            if (board[startX][startY] != null) {
                Piece piece = board[startX][startY];
                board[startX][startY] = null;
                board[endX][endY] = piece;
            } else {
                System.out.println("No piece found at the specified position.");
            }
        }
    }

    public static void main(String[] args) {
        Chess chess = new Chess();
        chess.playGame();
    }
}