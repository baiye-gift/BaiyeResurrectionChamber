using System.Collections.Generic;
using UnityEngine;

namespace Baiye.Resurrection.Presentation
{
    // Small pooled line marks attached to the building footprint. They add state
    // shapes over existing indicator symbols without changing the housing art.
    internal sealed class InstrumentMarks : MonoBehaviour
    {
        readonly List<LineRenderer> strokes = new List<LineRenderer>();
        Material material;
        Vector3 origin;
        int used, last = int.MinValue;
        bool unavailable;

        internal Vector3 Origin => origin;

        internal void ForgetState() { last = int.MinValue; }

        internal bool Begin(int state)
        {
            if (last == state || unavailable) return false;
            var building = GetComponent<Building>();
            var cells = building == null ? null : building.PlacementCells;
            if (cells == null || cells.Length == 0 || Grid.WidthInCells <= 0) return false;
            int first = int.MaxValue, right = 0, left = int.MaxValue;
            foreach (int cell in cells) {
                if (!Grid.IsValidCell(cell)) return false;
                first = Mathf.Min(first, cell);
                int x = cell % Grid.WidthInCells;
                left = Mathf.Min(left, x); right = Mathf.Max(right, x);
            }
            if (material == null) {
                var shader = Shader.Find("Sprites/Default");
                if (shader == null) { unavailable = true; return false; }
                material = new Material(shader);
            }
            origin = Grid.CellToPosCBC(first, Grid.SceneLayer.FXFront2);
            origin.x += (right + left) * .5f - first % Grid.WidthInCells;
            last = state; used = 0;
            foreach (var stroke in strokes) stroke.enabled = false;
            return true;
        }

        internal void Draw(Color color, float width, params float[] xy) => DrawAt(origin, color, width, xy);

        internal void DrawAt(Vector3 center, Color color, float width, params float[] xy)
        {
            if (used == strokes.Count) {
                var go = new GameObject("Instrument mark");
                go.layer = gameObject.layer;
                go.transform.SetParent(transform, false);
                var line = go.AddComponent<LineRenderer>();
                line.sharedMaterial = material; line.useWorldSpace = true;
                line.numCapVertices = 2; line.numCornerVertices = 2;
                strokes.Add(line);
            }
            var stroke = strokes[used++];
            stroke.startWidth = stroke.endWidth = width;
            stroke.startColor = stroke.endColor = color;
            stroke.positionCount = xy.Length / 2;
            for (int i = 0; i < xy.Length; i += 2)
                stroke.SetPosition(i / 2, center + new Vector3(xy[i], xy[i + 1], 0));
            stroke.enabled = true;
        }

        void OnDestroy() { if (material != null) Destroy(material); }
    }
}
