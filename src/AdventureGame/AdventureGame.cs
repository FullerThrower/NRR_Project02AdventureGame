namespace AdventureGame;

public class AdventureGame
{
	public readonly string GO_NORTH = "W";
	public readonly string GO_SOUTH = "S";
	public readonly string GO_EAST = "D";
	public readonly string GO_WEST = "A";
	public readonly string GET_LAMP = "L";
	public readonly string GET_KEY = "K";
	public readonly string OPEN_CHEST = "O";
	public readonly string QUIT = "Q";

	private Adventurer adventurer;
	private Room[,] dungeon;
	private int aRow;
	private int aCol;
	private bool isChestOpen;
	private bool hasPlayerQuit;
	private bool isAdventureAlive;
	private string lastDirection;

	private int exitRow;
	private int exitCol;

	private int grueRow;
	private int grueCol;

	private bool isGrueActive;
	private bool hasPlayerWon;

	public AdventureGame()
	{

	}

	public void Start()
	{
		Init();

		ShowGameStartScreen();

		string input;

		do
		{
			ShowScene();

			do
			{
				ShowInputOptions();

				input = GetInput();
			}
			while(!IsValidInput(input));

			ProcessInput(input);

			UpdateGameState();
		}
		while(!IsGameOver());

		ShowGameOverScreen();
	}

	private void Init()
	{
		adventurer = new Adventurer();

		Room r1 = new Room();
		r1.SetLit(true);
		r1.SetDescription("Room 1");
		r1.SetSouth(true);
		r1.SetEast(true);
		r1.SetLamp(true);
		r1.SetKey(true);

		Room r2 = new Room();
		r2.SetDescription("Room 2");
		r2.SetSouth(true);
		r2.SetWest(true);

		Room r3 = new Room();
		r3.SetLit(true);
		r3.SetDescription("Room 3");
		r3.SetNorth(true);
		r3.SetEast(true);
		r3.SetChest(true);


		Room r4 = new Room();
		r4.SetDescription("Room 4");
		r4.SetNorth(true);
		r4.SetWest(true);

		dungeon = new Room[,]
		{
			{ r1, r2 },
			{ r3, r4 }
		};

		aRow = 1;
		aCol = 0;

		isChestOpen = false;
		hasPlayerQuit = false;
		isAdventureAlive = true;

		lastDirection = string.Empty;

		string filePath = Path.Combine("res", "DungeonTemplate.txt");

		dungeon = DungeonLoader.Load(filePath);

		aRow = 1;
		aCol = 1;

		exitRow = DungeonLoader.LastExitRow;
		exitCol = DungeonLoader.LastExitCol;

		grueRow = DungeonLoader.LastGrueRow;
		grueCol = DungeonLoader.LastGrueCol;

		isGrueActive = false;
		hasPlayerWon = false;

	}

	private void ShowGameStartScreen()
	{
		Console.WriteLine("Welcome to Adventure Game!");
	}

	private void ShowScene()
	{
		var r = dungeon[aRow, aCol];

		if(adventurer.HasLamp() || r.IsLit())
		{
			Console.WriteLine(r.GetDescription());
		}
		else
		{
			Console.WriteLine("This room is pitch black!");
		}
	}

	private void ShowInputOptions()
	{
		string options = ""
		+ $"GO NORTH [{GO_NORTH}] | GO EAST [{GO_EAST}] | GET LAMP [{GET_LAMP}] | OPEN CHEST [{OPEN_CHEST}]\n"
		+ $"GO SOUTH [{GO_SOUTH}] | GO WEST [{GO_WEST}] | GET KEY  [{GET_KEY}] | QUIT       [{QUIT}]\n"
		+ $"> ";

		Console.Write(options);
	}

	private string GetInput()
	{
		return Console.ReadLine()!.ToUpper();
	}

	private bool IsValidInput(string input)
	{
		string[] validInputs = { GO_NORTH, GO_SOUTH, GO_EAST, GO_WEST, GET_LAMP, GET_KEY, OPEN_CHEST, QUIT };

		if(!validInputs.Contains(input))
		{
			Console.WriteLine("ERROR: Invalid input. Please try again.");
			return false;
		}

		return true;
	}

	private void ProcessInput(string input)
	{
		Room r = dungeon[aRow, aCol];

		if(!adventurer.HasLamp() && !r.IsLit() && input != lastDirection)
		{
			Console.WriteLine("You got eaten alive by the Grue!");
			isAdventureAlive = false;
		}
		else if(input == GO_NORTH)
		{
			GoNorth(r);
		}
		else if(input == GO_SOUTH)
		{
			GoSouth(r);
		}
		else if(input == GO_EAST)
		{
			GoEast(r);
		}
		else if(input == GO_WEST)
		{
			GoWest(r);
		}
		else if(input == GET_LAMP)
		{
			GetLamp(r);
		}
		else if(input == GET_KEY)
		{
			GetKey(r);
		}
		else if(input == OPEN_CHEST)
		{
			OpenChest(r);
		}
		else// if(input == QUIT)
		{
			Quit();
		}
	}

	private void UpdateGameState()
	{
		if (hasPlayerQuit)
		{
			return;
		}

		CheckGrueCaughtPlayer();

		if (!isAdventureAlive)
		{
			return;
		}

		CheckPlayerReachedExit();

		if (hasPlayerWon)
		{
			return;
		}

		if (isGrueActive)
		{
			MoveGrueTowardAdventurer();
			CheckGrueCaughtPlayer();
		}
	}

	private bool IsGameOver()
	{
		return hasPlayerWon || hasPlayerQuit || !isAdventureAlive;
	}

	private void ShowGameOverScreen()
	{
		if (hasPlayerWon)
		{
			Console.WriteLine("You escaped the dungeon with the treasure. You win!");
		}
		else if (hasPlayerQuit)
		{
			Console.WriteLine("You quit the game!");
		}
		else
		{
			Console.WriteLine("Game Over! The Grue ate you.");
		}
	}

	private void GoNorth(Room r)
	{
		if(r.HasNorth())
		{
			aRow -= 1;
			lastDirection = GO_SOUTH;
		}
		else
		{
			Console.WriteLine("You cannot go north!\a");
		}
	}

	private void GoSouth(Room r)
	{
		if(r.HasSouth())
		{
			aRow += 1;
			lastDirection = GO_NORTH;
		}
		else
		{
			Console.WriteLine("You cannot go south!\a");
		}
	}

	private void GoEast(Room r)
	{
		if(r.HasEast())
		{
			aCol += 1;
			lastDirection = GO_WEST;
		}
		else
		{
			Console.WriteLine("You cannot go east!\a");
		}
	}

	private void GoWest(Room r)
	{
		if(r.HasWest())
		{
			aCol -= 1;
			lastDirection = GO_EAST;
		}
		else
		{
			Console.WriteLine("You cannot go west!\a");
		}
	}

	private void GetLamp(Room r)
	{
		if(r.HasLamp())
		{
			Console.WriteLine("You got the lamp!");
			adventurer.SetLamp(true);
			r.SetLamp(false);
		}
		else
		{
			Console.WriteLine("There is no lamp in this room.");
		}
	}

	private void GetKey(Room r)
	{
		if(r.HasKey())
		{
			Console.WriteLine("You got the key!");
			adventurer.SetKey(true);
			r.SetKey(false);
		}
		else
		{
			Console.WriteLine("There is no key in this room.");
		}
	}

	private void OpenChest(Room r)
	{
		if(r.HasChest())
		{
			if(adventurer.HasKey())
			{
				Console.WriteLine("You opened the treasure chest!");
				Console.WriteLine("The Grue heard the chest open and is now chasing you!");

				isChestOpen = true;
				isGrueActive = true;
			}
			else
			{
				Console.WriteLine("You do not have the key!");
			}
		}
		else
		{
			Console.WriteLine("There is no chest in this room.");
		}
	}

	private void Quit()
	{
		Console.WriteLine("You quit the game!");
		hasPlayerQuit = true;
	}

	private void CheckPlayerReachedExit()
	{
		if (isChestOpen && aRow == exitRow && aCol == exitCol)
		{
			Console.WriteLine("You found the dungeon exit after opening the treasure chest!");
			hasPlayerWon = true;
		}
	}

	private void CheckGrueCaughtPlayer()
	{
		if (isGrueActive && aRow == grueRow && aCol == grueCol)
		{
			Console.WriteLine("The Grue caught you!");
			isAdventureAlive = false;
		}
	}

	private void MoveGrueTowardAdventurer()
	{
		var nextStep = GetNextGrueStep();

		if (nextStep == null)
		{
			return;
		}

		grueRow = nextStep.Value.row;
		grueCol = nextStep.Value.col;

		Console.WriteLine("The Grue moves closer...");
	}

	private (int row, int col)? GetNextGrueStep()
	{
		int rows = dungeon.GetLength(0);
		int cols = dungeon.GetLength(1);

		bool[,] visited = new bool[rows, cols];
		(int row, int col)[,] previous = new (int row, int col)[rows, cols];

		Queue<(int row, int col)> queue = new();

		queue.Enqueue((grueRow, grueCol));
		visited[grueRow, grueCol] = true;

		while (queue.Count > 0)
		{
			var current = queue.Dequeue();

			if (current.row == aRow && current.col == aCol)
			{
				break;
			}

			foreach (var neighbor in GetNeighbors(current.row, current.col))
			{
				if (!visited[neighbor.row, neighbor.col])
				{
					visited[neighbor.row, neighbor.col] = true;
					previous[neighbor.row, neighbor.col] = current;
					queue.Enqueue(neighbor);
				
				}
			}
		}

		if (!visited[aRow, aCol])
		{
			return null;
		}

		int stepRow = aRow;
		int stepCol = aCol;

		while (previous[stepRow, stepCol] != (grueRow, grueCol))
		{
			var previousStep = previous[stepRow, stepCol];
			stepRow = previousStep.row;
			stepCol = previousStep.col;
		}

		return (stepRow, stepCol);
	}

	private List<(int row, int col)> GetNeighbors(int row, int col)
	{
		List<(int row, int col)> neighbors = new();

		if (IsTraversable(row - 1, col))
		{
			neighbors.Add((row - 1, col));
		}

		if (IsTraversable(row + 1, col))
		{
			neighbors.Add((row + 1, col));
		}

		if (IsTraversable(row, col + 1))
		{
			neighbors.Add((row, col + 1));
		}

		if (IsTraversable(row, col - 1))
		{
			neighbors.Add((row, col - 1));
		
		}

		return neighbors;
	}

	private bool IsTraversable(int row, int col)
	{
		return row >= 0 &&
		 	  row < dungeon.GetLength(0) &&
			   col >= 0 &&
			   col < dungeon.GetLength(1) &&
			   dungeon[row, col] != null;
	}

}


