# SabreTools.Numerics.Extensions

This library contains numeric-related extensions with some functionality locked behind .NET version support.

Relies on functionality found in `SabreTools.IO.Extensions`, `SabreTools.Numerics`, and `SabreTools.Text.Extensions`.

| Class | Description |
| --- | --- |
| `BinaryReaderExtensions` | Extensions to `BinaryReader` allowing for endian-specific reads, peeking functionality, and try-read functionality for `SabreTools.Numerics`-defined types. |
| `BinaryWriterExtensions` | Extensions to `BinaryWriter` allowing for endian-specific writes for `SabreTools.Numerics`-defined types. |
| `ByteArrayExtensions` | Utility `byte[]` and `byte?[]` extensions related to numerics and math. |
| `ByteArrayReaderExtensions` | Extensions to `byte[]` allowing for endian-specific reads, peeking functionality, and try-read functionality, similar to a stream for `SabreTools.Numerics`-defined types. |
| `ByteArrayWriterExtensions` | Extensions to `byte[]` allowing for endian-specific writes, similar to a stream for `SabreTools.Numerics`-defined types. |
| `NumericExtensions` | Common numeric type extensions allowing for endian-specific processing. |
| `PrimitiveExtensions` | Extensions to numeric primatives allowing for various operations. |
| `StreamReaderExtensions` | Extensions to `Stream` allowing for endian-specific reads, peeking functionality, and try-read functionality for `SabreTools.Numerics`-defined types. |
| `StreamWriterExtensions` | Extensions to `Stream` allowing for endian-specific writes for `SabreTools.Numerics`-defined types. |
| `StringBuilderExtensions` | Formatting overloads for `StringBuilder` to allow for type-specific handling. |
| `StringExtensions` | Extensions to `String` allowing for various numeric operations. |
