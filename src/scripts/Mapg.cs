using Godot;
using System;
using Godot.Collections;


public partial class Mapg : TileMapLayer
{
	[Export] public FastNoiseLite Noise { get; set; }
	[Export] public FastNoiseLite NoiseT { get; set; }
	[Export] public int MapWidth { get; set; } = 500;
	[Export] public int MapHeight { get; set; } = 500;
	[Export] public Node2D Player { get; set; }
	
	private const int TerrainSet = 0;
    private const int WaterId = 0;
    private const int SandId = 1;
    private const int GrassId = 2;

	const int SourceId = 0;

	public override void _Ready()
	{
		
		Noise.Seed = (int)(GD.Randi() % 99999);
		Generate();
	}

	private void Generate()
	{
		var waterCells = new Array<Vector2I>();
        var sandCells = new Array<Vector2I>();
        var grassCells = new Array<Vector2I>();
	
		for (int x = -MapWidth/2; x < MapWidth/2; x++)
		{
			for (int y = -MapHeight/2; y < MapHeight/2; y++)
			{
				

				

				float heightValue = Noise.GetNoise2D(x, y);
				var coords = new Vector2I(x, y);

				

                if (heightValue < -0.2f)
                    waterCells.Add(coords);
                else if (heightValue < -0.15f)
                    grassCells.Add(coords);
                else
                    sandCells.Add(coords);

			}
		}
		SetCellsTerrainConnect(waterCells, TerrainSet, WaterId, false);
		SetCellsTerrainConnect(sandCells, TerrainSet, SandId, false);
		SetCellsTerrainConnect(grassCells, TerrainSet, GrassId, false);
	}

	

	
}
