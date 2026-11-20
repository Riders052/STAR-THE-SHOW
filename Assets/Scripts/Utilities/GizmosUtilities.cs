using UnityEngine;
using System.Collections.Generic;
using System;

public static class GizmosUtilities
{
    public const int ARC_RESOLUTION = 64;

    public static void DrawPolygon(Span<Vector3> points, Color color, float dashLength = 0)
    {
        Gizmos.color = color;

        for (int i = 0; i < points.Length; i++)
        {
            DrawLine(points[i % points.Length], points[(i + 1) % points.Length], color, dashLength);
        }
    }

    public static void DrawRectangle(Vector2 position, Vector2 size, Color color, float dashLength = 0)
    {
        List<Vector3> verts = new List<Vector3>()
            {
                position + new Vector2(-size.x / 2, -size.y / 2),
                position + new Vector2(-size.x / 2, size.y / 2),
                position + new Vector2(size.x / 2, size.y / 2),
                position + new Vector2(size.x / 2, -size.y / 2)
            };

        DrawPolygon(verts.ToArray(), color, dashLength);
    }

    public static Span<Vector3> DrawArc(Vector2 position, float radius, float startAngle, float endAngle, Color color)
    {
        if (startAngle == endAngle) return null;
        if (radius == 0) return null;

        Span<Vector3> points = stackalloc Vector3[ARC_RESOLUTION];

        for (int i = 0; i < ARC_RESOLUTION; i++)
        {
            Vector2 p = PointAtAngle(position, radius, Mathf.Lerp(startAngle, endAngle, (float)i / (ARC_RESOLUTION - 1)));

            points[i] = new Vector3(p.x, p.y, 0);
        }

        DrawPolygon(points, color);

        return points.ToArray();
    }

    public static void DrawNGon(Vector2 position, float radius, int points, Color color, float angle = 0)
    {
        if (points <= 2) return;
        if (radius == 0) return;

        Gizmos.color = color;

        for (int i = 0; i < points; i++)
        {
            Gizmos.DrawLine(PointAtAngle(position, radius, (360.0f * i / points) + angle), PointAtAngle(position, radius, (360.0f * (i + 1) / points) + angle));
        }
    }

    public static Span<Vector3> DrawCircle(Vector2 position, float radius, Color color) => DrawArc(position, radius, 0, 360, color);

    public static void DrawArrowHead(Vector3 start, Vector3 end, float arrowLinesLength, float arrowAngle, bool connectEnds = false)
    {
        if (start == end) return;

        Vector3 arrowDir = (end - start).normalized;

        Vector3 l = Quaternion.Euler(0, 0, -arrowAngle / 2) * -arrowDir * arrowLinesLength;
        Vector3 r = Quaternion.Euler(0, 0, arrowAngle / 2) * -arrowDir * arrowLinesLength;

        Gizmos.DrawRay(end, l);
        Gizmos.DrawRay(end, r);

        if (connectEnds) Gizmos.DrawLine(end + l, end + r);
    }

    public static void DrawArrow(Vector2 start, Vector2 end, float arrowLinesLength, float arrowAngle, Color color, bool connectEnds = false, bool onStart = false, bool onEnd = true, float dashLength = 0)
    {
        if (start == end) return;

        DrawLine(start, end, color, dashLength);

        if (onEnd)
        {
            DrawArrowHead(start, end, arrowLinesLength, arrowAngle, connectEnds);
        }
        if (onStart)
        {
            DrawArrowHead(end, start, arrowLinesLength, arrowAngle, connectEnds);
        }
    }

    public static void DrawLine(Vector2 start, Vector2 end, Color color, float dashLength = 0)
    {
        Gizmos.color = color;

        if (start == end) return;
        if (dashLength == 0)
        {
            Gizmos.DrawLine(start, end);
            return;
        }

        float length = Vector2.Distance(start, end);
        int dashAmount = Mathf.FloorToInt(length / dashLength);

        bool drawDash = true;

        Vector2 currPos = start;
        Vector2 step = (end - start).normalized * dashLength;

        for (int i = 0; i < dashAmount; i++)
        {
            if (drawDash)
            {
                Gizmos.DrawLine(currPos, currPos + step);
            }

            currPos += step;
            drawDash = !drawDash;
        }
    }


    static Vector2 PointAtAngle(Vector2 center, float radius, float theta) => center + new Vector2(Mathf.Cos(theta * Mathf.Deg2Rad), Mathf.Sin(theta * Mathf.Deg2Rad)) * radius;
}