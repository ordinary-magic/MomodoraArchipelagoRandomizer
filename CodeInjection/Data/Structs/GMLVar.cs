using Momo4Injection.Data.Enums;
using System;
using System.Runtime.InteropServices;

namespace Momo4Injection.Data.Structs {
    [StructLayout(LayoutKind.Sequential)]
    public struct GMLStringRef {
        public IntPtr StringPointer;
        public int RefCountGML;
        public int Size;

        public string ReadText() {
            return Marshal.PtrToStringAnsi(StringPointer) ?? string.Empty;
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct GMLValue {
        [FieldOffset(0x0)] public int ValueInt32;
        [FieldOffset(0x0)] public long ValueInt64;
        [FieldOffset(0x0)] public double ValueReal;
        [FieldOffset(0x0)] public IntPtr ValueString; // Pointer to a GMLStringRef
        [FieldOffset(0x0)] public IntPtr ValueArray;
        [FieldOffset(0x0)] public IntPtr ValuePointer;
        [FieldOffset(0x8)] public int Flag;
        [FieldOffset(0xC)] public int Type;

        public dynamic ReadValue() {
            switch (Type) {
                case (int)GMLType.INT32:
                    return ValueInt32;
                case (int)GMLType.INT64:
                    return ValueInt64;
                case (int)GMLType.REAL:
                    return ValueReal;
                case (int)GMLType.STRING:
                    return ValueString == IntPtr.Zero ? "" : Marshal.PtrToStructure<GMLStringRef>(ValueString).ReadText();
                case (int)GMLType.BOOL:
                    return Convert.ToBoolean(ValueReal);
                case (int)GMLType.ARRAY:
                    return ValueArray;
                case (int)GMLType.POINTER:
                    return ValuePointer;
                case (int)GMLType.UNDEFINED:
                default:
                    return null;
            }
        }

        public void SetReal(double value) {
            Type = (int)GMLType.REAL;
            ValueReal = value;
        }

        public void SetInt32(int value) {
            Type = (int)GMLType.INT32;
            ValueInt32 = value;
        }

        public void SetInt64(long value) {
            Type = (int)GMLType.INT64;
            ValueInt64 = value;
        }

        public void SetBool(bool value) {
            Type = (int)GMLType.BOOL;
            ValueReal = value ? 1 : 0;
        }

        //public void SetString(IntPtr value) {
        //    Type = (int)GMLType.STRING;
        //    ValueString = value;
        //}

        public void SetUndefined() {
            Type = (int)GMLType.UNDEFINED;
            ValuePointer = IntPtr.Zero;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VariablePointer {
        public IntPtr ValuePointer;
        public uint Id;
        public uint NameHash;
    }
}