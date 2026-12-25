using Godot;
using System;
using System.Collections.Generic;

public class SpawnPass : IGenerationPass
{
    public void Execute(GenerateContext ctx)
    {
        var rng = new RandomNumberGenerator { Seed = (ulong)ctx.seed + 10 };
        var trees = new HashSet<Vector2I>(ctx.Trees);

        // 1. Пытаемся найти траву без дерева
        if (TryPick(ctx.Grass, trees, ctx, rng, out var spawn))
        {
            ctx.PlayerSpawn = spawn;
            return;
        }

        // 2. Если травы нет — берём песок без дерева
        if (TryPick(ctx.Sand, trees, ctx, rng, out spawn))
        {
            ctx.PlayerSpawn = spawn;
            return;
        }

        // 3. Крайний случай — просто любая не вода
        for (int i = 0; i < 2000; i++)
        {
            int x = rng.RandiRange(-ctx.HalfWidth, ctx.HalfWidth - 1);
            int y = rng.RandiRange(-ctx.HalfHeight, ctx.HalfHeight - 1);
            if (!ctx.IsWater(x, y))
            {
                ctx.PlayerSpawn = new Vector2I(x, y);
                return;
            }
        }

        ctx.PlayerSpawn = Vector2I.Zero;
    }

    private static bool TryPick(List<Vector2I> cells, HashSet<Vector2I> trees,
                                GenerateContext ctx, RandomNumberGenerator rng,
                                out Vector2I result)
    {
        result = Vector2I.Zero;
        if (cells.Count == 0) return false;

        // Несколько случайных попыток, чтобы не перебирать весь список
        for (int i = 0; i < 500; i++)
        {
            var c = cells[rng.RandiRange(0, cells.Count - 1)];
            if (trees.Contains(c)) continue;
            if (ctx.IsWater(c.X, c.Y)) continue;

            // Дополнительно: чтобы игрок не спавнился вплотную к воде
            if (ctx.IsWater(c.X + 1, c.Y) || ctx.IsWater(c.X - 1, c.Y) ||
                ctx.IsWater(c.X, c.Y + 1) || ctx.IsWater(c.X, c.Y - 1))
                continue;

            result = c;
            return true;
        }

        // Если 500 попыток не хватило — берём первую подходящую из списка
        foreach (var c in cells)
        {
            if (!trees.Contains(c) && !ctx.IsWater(c.X, c.Y))
            {
                result = c;
                return true;
            }
        }

        return false;
    }
}