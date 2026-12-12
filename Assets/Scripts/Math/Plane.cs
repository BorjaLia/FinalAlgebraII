using System;

namespace CustomMath
{
    [System.Serializable]
    public struct MyPlane : IEquatable<MyPlane>
    {

        #region Variables
        public Vec3 normal;
        public float distance;

        public readonly MyPlane flipped { get { return new MyPlane(-normal, -distance); } }

        #endregion

        #region Constants
        public const float epsilon = 1e-05f;
        #endregion

        #region Default Values
        // public static Vec3 Zero { get { return new Vec3(0.0f, 0.0f, 0.0f); } }

        #endregion

        #region Constructors
        public MyPlane(Vec3 inNormal, Vec3 inPoint)
        {
            this.normal = inNormal.normalized;
            this.distance = -Vec3.Dot(this.normal, inPoint);
        }

        public MyPlane(Vec3 inNormal, float d)
        {
            this.normal = inNormal.normalized;
            this.distance = d;
        }

        public MyPlane(Vec3 a, Vec3 b, Vec3 c)
        {
            //this.normal = Vec3.Cross(a - c, b - c).normalized;
            this.normal = Vec3.Cross(b - a, c - a).normalized;
            this.distance = -Vec3.Dot(this.normal, a);
        }

        #endregion

        #region Operators
        public static bool operator ==(MyPlane lhs, MyPlane rhs)
        {
            return (lhs.normal == rhs.normal) && (lhs.distance == rhs.distance);
        }
        public static bool operator !=(MyPlane lhs, MyPlane rhs)
        {
            return (lhs.normal != rhs.normal) || (lhs.distance != rhs.distance);
        }

        #endregion

        #region Functions

        public static MyPlane Translate(MyPlane plane, Vec3 translation)
        {
            return new MyPlane(plane.normal, plane.distance - Vec3.Dot(plane.normal, translation));
        }

        public void Translate(Vec3 translation)
        {
            //distance = Vec3.Project(translation, this.normal).magnitude;
            this.distance -= Vec3.Dot(this.normal, translation);
        }

        public Vec3 ClosestPointOnPlane(Vec3 point)
        {
            //return Vec3.Project(point,Vec3.Cross(this.normal,Vec3.Cross(normal,point))) + (normal*distance);
            float distToPlane = GetDistanceToPoint(point);
            return point - (this.normal * distToPlane);
        }

        public void Flip()
        {
            this.normal = -this.normal;
            this.distance = -this.distance;
        }

        public float GetDistanceToPoint(Vec3 point)
        {
            return Vec3.Dot(this.normal, point) + this.distance;
        }

        public bool GetSide(Vec3 point)
        {
            return (GetDistanceToPoint(point) > 0.0f);
        }

        public bool SameSide(Vec3 inPt0, Vec3 inPt1)
        {
            return (GetSide(inPt0) == GetSide(inPt1));
        }

        public void Set3Points(Vec3 a, Vec3 b, Vec3 c)
        {
            this.normal = Vec3.Cross(b - a, c - a).normalized;
            this.distance = -Vec3.Dot(this.normal, a);
        }
        public void SetNormalAndPosition(Vec3 inNormal, Vec3 inPoint)
        {
            this.normal = inNormal.normalized;
            this.distance = -Vec3.Dot(this.normal, inPoint);
        }

        //Intersect two planes to get the line of intersection
        public static bool PlaneIntersect(MyPlane p1, MyPlane p2, out Vec3 linePoint, out Vec3 lineDir)
        {
            Vec3 dir = Vec3.Cross(p1.normal, p2.normal);
            float dirSqrMag = dir.sqrMagnitude;

            if (dirSqrMag < epsilon)
            {
                linePoint = Vec3.zero;
                lineDir = Vec3.zero;
                return false;
            }

            lineDir = dir.normalized;

            // Start on p1, walk along p1 perpendicular to the line until we hit p2
            Vec3 pointOnP1 = p1.ClosestPointOnPlane(Vec3.zero);
            Vec3 dirOnP1 = Vec3.Cross(p1.normal, lineDir);

            return LineIntersect(p2, pointOnP1, dirOnP1, out linePoint);
        }

        // Intersect a plane with a line to get the point of intersection
        public static bool LineIntersect(MyPlane plane, Vec3 linePoint, Vec3 lineDir, out Vec3 point)
        {
            float denom = Vec3.Dot(plane.normal, lineDir);

            if (Math.Abs(denom) < epsilon)
            {
                point = Vec3.zero;
                return false;
            }

            float t = -plane.GetDistanceToPoint(linePoint) / denom;
            point = linePoint + lineDir * t;
            return true;
        }

        // Intersect three planes to get the point of intersection
        public static bool TriPlaneIntersect(MyPlane p1, MyPlane p2, MyPlane p3, out Vec3 point)
        {
            if (!PlaneIntersect(p1, p2, out Vec3 linePoint, out Vec3 lineDir))
            {
                point = Vec3.zero;
                return false;
            }

            return LineIntersect(p3, linePoint, lineDir, out point);
        }

        #endregion

        #region Internals
        public override bool Equals(object other)
        {
            if (!(other is MyPlane)) return false;
            return Equals((MyPlane)other);
        }

        public bool Equals(MyPlane other)
        {
            return (this.normal == other.normal && distance == other.distance);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(this.normal.GetHashCode(), this.distance.GetHashCode());
            //return normal.GetHashCode() ^ distance.GetHashCode();
        }
        public override string ToString()
        {
            return "Normal: " + this.normal.ToString() + " Distance: " + this.distance.ToString();
        }
        #endregion
    }
}