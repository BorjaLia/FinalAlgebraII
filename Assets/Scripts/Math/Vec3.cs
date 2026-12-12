using UnityEngine;
using System;

namespace CustomMath
{
    [System.Serializable]
    public struct Vec3 : IEquatable<Vec3>
    {
        #region Variables
        public float x;
        public float y;
        public float z;

        public float sqrMagnitude { get { return SqrMagnitude(this); } }
        public Vec3 normalized { get { return new Vec3(this.x / magnitude, this.y / magnitude, this.z / magnitude); } }
        public float magnitude { get { return Magnitude(this); } }
        #endregion

        #region constants
        public const float epsilon = 1e-05f;
        #endregion

        #region Default Values
        public static Vec3 zero { get { return new Vec3(0.0f, 0.0f, 0.0f); } }
        public static Vec3 one { get { return new Vec3(1.0f, 1.0f, 1.0f); } }
        public static Vec3 forward { get { return new Vec3(0.0f, 0.0f, 1.0f); } }
        public static Vec3 back { get { return new Vec3(0.0f, 0.0f, -1.0f); } }
        public static Vec3 right { get { return new Vec3(1.0f, 0.0f, 0.0f); } }
        public static Vec3 left { get { return new Vec3(-1.0f, 0.0f, 0.0f); } }
        public static Vec3 up { get { return new Vec3(0.0f, 1.0f, 0.0f); } }
        public static Vec3 down { get { return new Vec3(0.0f, -1.0f, 0.0f); } }
        public static Vec3 positiveInfinity { get { return new Vec3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity); } }
        public static Vec3 negativeInfinity { get { return new Vec3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity); } }
        #endregion                                                                                                                                                                               

        #region Constructors
        public Vec3(float x, float y)
        {
            this.x = x;
            this.y = y;
            this.z = 0.0f;
        }

        public Vec3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Vec3(Vec3 v3)
        {
            this.x = v3.x;
            this.y = v3.y;
            this.z = v3.z;
        }

        public Vec3(Vector3 v3)
        {
            this.x = v3.x;
            this.y = v3.y;
            this.z = v3.z;
        }

        public Vec3(Vector2 v2)
        {
            this.x = v2.x;
            this.y = v2.y;
            this.z = 0.0f;
        }
        #endregion

        #region Operators
        public static bool operator ==(Vec3 left, Vec3 right)
        {
            float diff_x = left.x - right.x;
            float diff_y = left.y - right.y;
            float diff_z = left.z - right.z;
            float sqrmag = diff_x * diff_x + diff_y * diff_y + diff_z * diff_z;

            //comparing this way is more precise
            return sqrmag < epsilon * epsilon;
            
            //this is less precise
            //return (diff_x < epsilon && diff_y < epsilon && diff_z < epsilon);
        }

        public static bool operator !=(Vec3 left, Vec3 right)
        {
            return !(left == right);
        }

        public static Vec3 operator +(Vec3 leftV3, Vec3 rightV3)
        {
            return new Vec3(leftV3.x + rightV3.x, leftV3.y + rightV3.y, leftV3.z + rightV3.z);
        }

        public static Vec3 operator -(Vec3 leftV3, Vec3 rightV3)
        {
            return new Vec3(leftV3.x - rightV3.x, leftV3.y - rightV3.y, leftV3.z - rightV3.z);
        }

        public static Vec3 operator -(Vec3 v3)
        {
            return new Vec3(-v3.x, -v3.y, -v3.z);
        }

        public static Vec3 operator *(Vec3 v3, float scalar)
        {
            return new Vec3(v3.x * scalar, v3.y * scalar, v3.z * scalar);
        }
        public static Vec3 operator *(float scalar, Vec3 v3)
        {
            return new Vec3(v3.x * scalar, v3.y * scalar, v3.z * scalar);
        }
        public static Vec3 operator /(Vec3 v3, float scalar)
        {
            return new Vec3(v3.x / scalar, v3.y / scalar, v3.z / scalar);
        }

        public static implicit operator Vector3(Vec3 v3)
        {
            return new Vector3(v3.x, v3.y, v3.z);
        }

        public static implicit operator Vector2(Vec3 v2)
        {
            return new Vector3(v2.x, v2.y);
        }
        #endregion

        #region Functions
        public override string ToString()
        {
            return "X = " + x.ToString() + "   Y = " + y.ToString() + "   Z = " + z.ToString();
        }
        public static float Angle(Vec3 from, Vec3 to)
        {
            return System.MathF.Acos(Dot(from.normalized, to.normalized)) * Mathf.Rad2Deg;
        }
        public static Vec3 ClampMagnitude(Vec3 vector, float maxLength)
        {
            return ((vector.magnitude <= maxLength) ? vector : (vector.normalized * maxLength));
        }
        public static float Magnitude(Vec3 vector)
        {
            return System.MathF.Sqrt((vector.x * vector.x) + (vector.y * vector.y) + (vector.z * vector.z));
        }
        public static Vec3 Cross(Vec3 a, Vec3 b)
        {
            return new Vec3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        }
        public static float Distance(Vec3 a, Vec3 b)
        {
            return Magnitude(a - b);
        }
        public static float Dot(Vec3 a, Vec3 b)
        {
            return (a.x * b.x + a.y * b.y + a.z * b.z);
        }
        public static Vec3 Lerp(Vec3 a, Vec3 b, float t)
        {
            t = System.Math.Clamp(t, 0.0f, 1.0f);

            //return new Vec3(a * (1.0f - t) + b * t); //mi implementacion
            return new Vec3(a + (b - a) * t);
        }
        public static Vec3 LerpUnclamped(Vec3 a, Vec3 b, float t)
        {
            //return new Vec3(a * (1.0f - t) + b * t); //mi implementacion
            return new Vec3(a + (b - a) * t);
        }
        public static Vec3 Max(Vec3 a, Vec3 b)
        {
            //return a.magnitude > b.magnitude ? a : b;
            return new Vec3(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y), Mathf.Max(a.z, b.z));
        }
        public static Vec3 Min(Vec3 a, Vec3 b)
        {
            //return a.magnitude < b.magnitude ? a : b;
            return new Vec3(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Min(a.z, b.z));
        }
        public static float SqrMagnitude(Vec3 vector)
        {
            return ((vector.x * vector.x) + (vector.y * vector.y) + (vector.z * vector.z));
        }
        public static Vec3 Project(Vec3 vector, Vec3 onNormal)
        {
            Vec3 normalized = onNormal.normalized;
            float mag = Dot(vector, normalized);
            return (normalized * mag);
        }
        public static Vec3 Reflect(Vec3 inDirection, Vec3 inNormal)
        {
            //return inDirection - 2 * inNormal.normalized * Dot(inDirection,inNormal.normalized); //resultado de Unity

            return (Project(-inDirection, inNormal.normalized) * 2) + inDirection;
        }
        public void Set(float newX, float newY, float newZ)
        {
            this.x = newX;
            this.y = newY;
            this.z = newZ;
            return;
        }
        public void Scale(Vec3 scale)
        {
            this.x *= scale.x;
            this.y *= scale.y;
            this.z *= scale.z;
        }
        public void Normalize()
        {
            float m = magnitude;

            this.x /= m;
            this.y /= m;
            this.z /= m;
        }
        #endregion

        #region Internals
        public override bool Equals(object other)
        {
            if (!(other is Vec3)) return false;
            return Equals((Vec3)other);
        }

        public bool Equals(Vec3 other)
        {
            return x == other.x && y == other.y && z == other.z;
        }

        public override int GetHashCode()
        {
            return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2);
        }
        #endregion
    }
}