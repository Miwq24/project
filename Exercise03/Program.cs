Console.WriteLine($"- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -\n" +
                  $"{"Type",-10} {"Byte(s) of memory",-10} {"Min", 33} {"Max",30}\n" +
                  $"- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -");
Console.WriteLine($"{"sbyte",-10} {sizeof(sbyte),-10} {sbyte.MinValue,40} {sbyte.MaxValue,30}");
Console.WriteLine($"{"byte",-10} {sizeof(byte),-10} {byte.MinValue,40} {byte.MaxValue,30}");
Console.WriteLine($"{"short",-10} {sizeof(short),-10} {short.MinValue,40} {short.MaxValue,30}");
Console.WriteLine($"{"ushort",-10} {sizeof(ushort),-10} {ushort.MinValue,40} {ushort.MaxValue,30}");
Console.WriteLine($"{"int",-10} {sizeof(int),-10} {int.MinValue,40} {int.MaxValue,30}");
Console.WriteLine($"{"uint",-10} {sizeof(uint),-10} {uint.MinValue,40} {uint.MaxValue,30}");
Console.WriteLine($"{"long",-10} {sizeof(long),-10} {long.MinValue,40} {long.MaxValue,30}");
Console.WriteLine($"{"ulong",-10} {sizeof(ulong),-10} {ulong.MinValue,40} {ulong.MaxValue,30}");
Console.WriteLine($"{"float",-10} {sizeof(float),-10} {float.MinValue,40} {float.MaxValue,30}");
Console.WriteLine($"{"double",-10} {sizeof(double),-10} {double.MinValue,40} {double.MaxValue,30}");
Console.WriteLine($"{"decimal",-10} {sizeof(decimal),-10} {decimal.MinValue,40} {decimal.MaxValue,30}");