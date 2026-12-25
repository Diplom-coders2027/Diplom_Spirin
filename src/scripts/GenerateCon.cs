using Godot;
using System.Collections.Generic;

public class GenerateContext
    {
        public int seed;
        
        public FastNoiseLite NoiseHeight;
        public FastNoiseLite NoiseT;
		public FastNoiseLite NoiseTr;
        public int MapWidth, MapHeight;
        public int HalfWidth  => MapWidth  / 2;
        public int HalfHeight => MapHeight / 2;

        // Сырые данные, которые считают ранние пассы
        public float[] HeightMap;   // [-1..1]
        public float[] TempMap;     // [-1..1]

        // Результаты по слоям
        public readonly List<Vector2I> Water = new();
        public readonly List<Vector2I> Sand  = new();
        public readonly List<Vector2I> Grass = new();
        public readonly List<Vector2I> Trees = new();

        public Vector2I PlayerSpawn;

        public int Index(int x, int y) => (y + HalfHeight) * MapWidth + (x + HalfWidth);
        public Vector2I ToCoords(int ix, int iy) => new(ix - HalfWidth, iy - HalfHeight);

        public bool IsWater(int x, int y)
        {
            if (x < -HalfWidth || x >= HalfWidth || y < -HalfHeight || y >= HalfHeight)
                return true;
            return HeightMap[Index(x, y)] < -0.20f;
        }


    }
public interface IGenerationPass
{
    void Execute(GenerateContext ctx);
}