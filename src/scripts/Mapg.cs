using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;




public partial class Mapg : TileMapLayer
{
	[Export] public FastNoiseLite NoiseHeight { get; set; }
    [Export] public FastNoiseLite NoiseTree   { get; set; }
    [Export] public int MapWidth  { get; set; } = 500;
    [Export] public int MapHeight { get; set; } = 500;

    [Export] public Node2D Player {get; set;}

    [Export] public TileMapLayer TreesLayer   { get; set; }

    //Константы террейнов 
    private const int TerrainSet = 0;
    private const int WaterId = 0;
    private const int SandId  = 1;
    private const int GrassId = 2;

    private const int TreesSourceId = 0;
    private static readonly Vector2I[] TreeAtlasCoords =
    {
        new Vector2I(0, 1),
        new Vector2I(2, 1),
        new Vector2I(0, 3),
        new Vector2I(1, 3),
    };
    private static readonly Vector2I Treev1 = new Vector2I(2, 1);
    private static readonly Vector2I Treev2 = new Vector2I(2, 1);

    //Состояние генерации
    private GenerateContext _ctx;
    private IGenerationPass[] _passes;

    public override void _Ready()
    {
        GenerateAsync();
    }

    private async void GenerateAsync()
    {
        try
        {
            
            int seed = (int)(GD.Randi() & 0x7FFFFFFF);
            NoiseHeight.Seed = seed;
            NoiseTree.Seed = (int)(GD.Randi() & 0x7FFFFFFF);

            _ctx = new GenerateContext
            {
                seed        = seed,
                NoiseHeight = NoiseHeight,
                NoiseTr = NoiseTree,
                MapWidth    = MapWidth,
                MapHeight   = MapHeight,
                HeightMap   = new float[MapWidth * MapHeight],
                TempMap     = new float[MapWidth * MapHeight],
            };

            // Сборка пассов 
            _passes = new IGenerationPass[]
            {
                new TerrainPass(),      
                new TreesPass(0.35f),   
                new SpawnPass(),

            };

           
            await Task.Run(() =>
            {
                foreach (var pass in _passes)
                    pass.Execute(_ctx);
            });

          
            Apply();
        }
        catch (Exception e)
        {
            GD.PushError(e.ToString());
        }
    }

    private void Apply()
    {
        
        Clear();
        TreesLayer.Clear();

      
        SetCellsTerrainConnect(ToGodot(_ctx.Water), TerrainSet, WaterId, false);
        SetCellsTerrainConnect(ToGodot(_ctx.Sand),  TerrainSet, SandId,  false);
        SetCellsTerrainConnect(ToGodot(_ctx.Grass), TerrainSet, GrassId, false);

        var rng = new RandomNumberGenerator { Seed = (ulong)_ctx.seed + 3 };
        foreach (var c in _ctx.Trees)
        {
                int variant = rng.RandiRange(0, TreeAtlasCoords.Length - 1);
                TreesLayer.SetCell(c, TreesSourceId, TreeAtlasCoords[variant]);
        }
        if (Player != null)
        {
            Vector2 worldPos = ToGlobal(MapToLocal(_ctx.PlayerSpawn));
            Player.GlobalPosition = worldPos;

           
            if (Player is CharacterBody2D body)
                body.Velocity = Vector2.Zero;
        }
    }

    private static Godot.Collections.Array<Vector2I> ToGodot(List<Vector2I> list)
    {
        return new Godot.Collections.Array<Vector2I>(list);
    }
}