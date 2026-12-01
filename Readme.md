# 🎮 Tic-Tac-Toe Game – Windows Forms

A two-player Tic-Tac-Toe game built with **C# and Windows Forms (.NET Framework 4.8)**, featuring a custom-designed interface, interactive gameplay, automatic winner detection, and game reset functionality.

## 📸 Screenshots

### Game Interface

\<p align="center">
&#x20; \<img src="Game-Screenshots/Startup_Screen.png" width="85%" alt="Tic Tac Toe - Startup Screen"/>
&#x20; \<br/>
&#x20; \<em>Initial game screen with Player 1 ready to start.\</em>
\</p>

### Gameplay & Game States

\<table> \<tr> \<td align="center"> \<img src="Game-Screenshots/After_Reset_Game.png" width="100%" alt="After Reset Game"/> \<br/> \<b>After Reset\</b> \<br/> \<sub>Board cleared and Player 1's turn restored.\</sub> \</td> \<td align="center"> \<img src="Game-Screenshots/Player_Win.png" width="100%" alt="Player Wins"/> \<br/> \<b>Player Wins\</b> \<br/> \<sub>Winning combination highlighted in green.\</sub> \</td> \</tr> \<tr> \<td align="center" colspan="2"> \<img src="Game-Screenshots/After_Win_Disable_Buttons.png" width="85%" alt="Game Over - Buttons Disabled"/> \<br/> \<b>Game Over\</b> \<br/> \<sub>Winning result displayed and gameplay buttons disabled.\</sub> \</td> \</tr> \</table>

## ✨ Features

- **Two-Player Gameplay:** Players take turns using X and O.
- **Turn Management:** Automatically switches between Player 1 and Player 2.
- **Winner Detection:** Checks all rows, columns, and diagonals to determine the winner.
- **Winning Highlight:** Highlights the three winning cells in green.
- **Draw Detection:** Detects when all cells are occupied without a winner.
- **Game Over Handling:** Disables all game buttons when the game ends.
- **Reset Functionality:** Resets the board and restores the initial game state.
- **Custom UI Design:** Custom background, game board, and visual elements.
- **Custom Graphics:** Uses GDI+ drawing with anti-aliasing, shadows, and glow effects.

## 🛠️ Technologies Used

- **C#**
- **Windows Forms (WinForms)**
- **.NET Framework 4.8**
- **Visual Studio**
- **GDI+ (System.Drawing)**

## 🎯 Game Rules

1. The game is played between two players.
2. Player 1 uses **X**, while Player 2 uses **O**.
3. Players take turns selecting an empty cell.
4. The first player to get three matching symbols in a row, column, or diagonal wins.
5. If all nine cells are occupied without a winner, the game ends in a draw.
6. The game can be restarted at any time using the **Reset Game** button.

## 🚀 Getting Started

### Prerequisites

- Windows operating system.
- Visual Studio with Windows Forms development support.
- .NET Framework 4.8.

### Installation & Running

1. Clone the repository:

    ```bash
    git clone https://github.com/ahmed-aboalazayem/Tic-Tac-Toe-Game-WinForms.git
    ```

2. Navigate to the project directory:

    ```bash
    cd Tic-Tac-Toe-Game-WinForms
    ```

3. Open `Tic-Tac-Toe-Game-Project.slnx` in Visual Studio.

4. Build the solution.

5. Run the application.

## 📁 Project Structure

```text
Tic-Tac-Toe-Game-Project/
│
├── Game-Screenshots/
│   ├── Startup_Screen.png
│   ├── After_Reset_Game.png
│   ├── Player_Win.png
│   └── After_Win_Disable_Buttons.png
│
├── Properties/
│
├── Resources/
│   ├── none.png
│   ├── X.png
│   ├── O.png
│   └── spider-man-background.png
│
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
├── App.config
│
├── Tic-Tac-Toe-Game-Project.csproj
├── Tic-Tac-Toe-Game-Project.slnx
│
└── .gitignore
```

## 👨‍💻 Author

**Ahmed Aboalazayem**

GitHub: [@ahmed-aboalazayem](https://github.com/ahmed-aboalazayem)

---

\<p align="center">
&#x20; \<b>Built with C# and Windows Forms ❤️\</b>
\</p>
