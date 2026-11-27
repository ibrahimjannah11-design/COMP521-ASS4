using System.Collections.Generic;

//DONE (perhaps?)

public class GoapPlanner
{
    public int maxExpansions = 2000;   // !! add cap so doesnt go onr 4ever

    class Node
    {
        public WorldState state;
        public Node parent;
        public GoapAction action;
        public float g; //total cost
    }

    public List<GoapAction> Plan(
        WorldState start,
        Goal goal,
        List<GoapAction> availableActions)
    {
        List<Node> open = new List<Node>();

        Dictionary<WorldState, float> bestCost =
            new Dictionary<WorldState, float>();

        open.Add(new Node
        {
            state = start,
            g = 0f
        });

        bestCost[start] = 0f;

        int expansions = 0;

        while (open.Count > 0 &&
               expansions < maxExpansions)
        {
            int bestIndex = 0;
            float bestF = float.MaxValue;

            for (int i = 0; i < open.Count; i++)
            {
                float f =
                    open[i].g +
                    goal.Heuristic(open[i].state);

                if (f < bestF)
                {
                    bestF = f;
                    bestIndex = i;
                }
            }

            Node current = open[bestIndex];
            open.RemoveAt(bestIndex);

            if (goal.IsSatisfied(current.state))
            {
                return BuildPath(current);
            }

            expansions++;

            foreach (GoapAction a in availableActions)
            {
                if (!a.IsApplicable(current.state))
                {
                    continue;
                }

                WorldState next =
                    a.Apply(current.state);

                float g =
                    current.g +
                    a.Cost(current.state);

                float oldCost;

                if (bestCost.TryGetValue(next, out oldCost)
                    && oldCost <= g)
                {
                    continue;
                }

                bestCost[next] = g;

                open.Add(new Node
                {
                    state = next,
                    parent = current,
                    action = a,
                    g = g
                });
            }
        }

        return null;
    }

    List<GoapAction> BuildPath(Node goalNode)
    {
        List<GoapAction> path =
            new List<GoapAction>();

        for (Node n = goalNode;
            n.parent != null;
            n = n.parent)
        {
            path.Insert(0, n.action);
        }

        return path;
    }
}