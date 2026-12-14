#if XBOX
using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Veldrid;
using Veldrid.SPIRV;

namespace osu.Framework.Graphics.Shaders
{
    internal static class XboxShaderCache
    {
        private const uint magic = 0x43535841;
        private const int version = 3;
        private const int max_payload = 32 * 1024 * 1024;
        private const int max_blob = 8 * 1024 * 1024;
        private const int max_elements = 4096;
        private const int max_layouts = 256;

        public static void Write(Stream stream, object compilation)
        {
            using var payload = new MemoryStream();

            using (var writer = new BinaryWriter(
                payload, Encoding.UTF8, true))
            {
                switch (compilation)
                {
                    case VertexFragmentShaderCompilation vf:
                        writer.Write((byte)1);
                        writeBytes(writer, vf.VertexBytes);
                        writeBytes(writer, vf.FragmentBytes);
                        writeText(writer, vf.VertexText);
                        writeText(writer, vf.FragmentText);
                        writeReflection(writer, vf.Reflection);
                        break;

                    case ComputeProgramCompilation cp:
                        writer.Write((byte)2);
                        writeBytes(writer, cp.ProgramBytes);
                        writeText(writer, cp.ProgramText);
                        writeReflection(writer, cp.Reflection);
                        break;

                    default:
                        throw new InvalidDataException(
                            "Unsupported shader cache type.");
                }
            }

            if (payload.Length > max_payload)
                throw new InvalidDataException(
                    "Shader cache payload too large.");

            byte[] data = payload.ToArray();
            byte[] checksum = SHA256.HashData(data);

            using var output = new BinaryWriter(
                stream, Encoding.UTF8, true);

            output.Write(magic);
            output.Write(version);
            output.Write(data.Length);
            output.Write(checksum);
            output.Write(data);
        }

        public static object Read(Stream stream)
        {
            using var input = new BinaryReader(
                stream, Encoding.UTF8, true);

            if (input.ReadUInt32() != magic ||
                input.ReadInt32() != version)
                throw new InvalidDataException(
                    "Invalid shader cache header.");

            int length = readCount(input, max_payload);
            byte[] checksum = readExact(input, 32);
            byte[] data = readExact(input, length);

            if (!CryptographicOperations.FixedTimeEquals(
                checksum, SHA256.HashData(data)))
                throw new InvalidDataException(
                    "Shader cache checksum mismatch.");

            if (stream.ReadByte() != -1)
                throw new InvalidDataException(
                    "Unexpected shader cache trailing data.");

            using var payload = new MemoryStream(data, false);
            using var reader = new BinaryReader(payload);

            object result;

            switch (reader.ReadByte())
            {
                case 1:
                    result = new VertexFragmentShaderCompilation
                    {
                        VertexBytes = readBytes(reader),
                        FragmentBytes = readBytes(reader),
                        VertexText = readText(reader),
                        FragmentText = readText(reader),
                        Reflection = readReflection(reader),
                        WasCached = true
                    };
                    break;

                case 2:
                    result = new ComputeProgramCompilation
                    {
                        ProgramBytes = readBytes(reader),
                        ProgramText = readText(reader),
                        Reflection = readReflection(reader),
                        WasCached = true
                    };
                    break;

                default:
                    throw new InvalidDataException(
                        "Unknown shader cache type.");
            }

            if (payload.Position != payload.Length)
                throw new InvalidDataException(
                    "Unexpected shader payload data.");

            return result;
        }

        private static void writeReflection(
            BinaryWriter writer, SpirvReflection reflection)
        {
            writeCount(writer,
                reflection.VertexElements.Length,
                max_elements);

            foreach (var vertex in reflection.VertexElements)
            {
                writeText(writer, vertex.Name);
                writer.Write((int)vertex.Semantic);
                writer.Write((int)vertex.Format);
                writer.Write(vertex.Offset);
            }

            writeCount(writer,
                reflection.ResourceLayouts.Length,
                max_layouts);

            foreach (var layout in reflection.ResourceLayouts)
            {
                writeCount(writer,
                    layout.Elements.Length,
                    max_elements);

                foreach (var element in layout.Elements)
                {
                    writeText(writer, element.Name);
                    writer.Write((int)element.Kind);
                    writer.Write((int)element.Stages);
                    writer.Write((int)element.Options);
                }
            }
        }

        private static SpirvReflection readReflection(
            BinaryReader reader)
        {
            var vertices = new VertexElementDescription[
                readCount(reader, max_elements)];

            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = new VertexElementDescription(
                    readText(reader),
                    (VertexElementSemantic)reader.ReadInt32(),
                    (VertexElementFormat)reader.ReadInt32(),
                    reader.ReadUInt32());
            }

            var layouts = new ResourceLayoutDescription[
                readCount(reader, max_layouts)];

            for (int i = 0; i < layouts.Length; i++)
            {
                var elements = new ResourceLayoutElementDescription[
                    readCount(reader, max_elements)];

                for (int j = 0; j < elements.Length; j++)
                {
                    elements[j] =
                        new ResourceLayoutElementDescription(
                            readText(reader),
                            (ResourceKind)reader.ReadInt32(),
                            (ShaderStages)reader.ReadInt32(),
                            (ResourceLayoutElementOptions)
                                reader.ReadInt32());
                }

                layouts[i] = new ResourceLayoutDescription(elements);
            }

            return new SpirvReflection(vertices, layouts);
        }

        private static int readCount(
            BinaryReader reader, int maximum)
        {
            int count = reader.ReadInt32();

            if (count < 0 || count > maximum)
                throw new InvalidDataException(
                    "Invalid shader cache length.");

            return count;
        }

        private static void writeCount(
            BinaryWriter writer, int count, int maximum)
        {
            if (count < 0 || count > maximum)
                throw new InvalidDataException(
                    "Shader cache length exceeds limit.");

            writer.Write(count);
        }

        private static byte[] readExact(
            BinaryReader reader, int length)
        {
            byte[] data = reader.ReadBytes(length);

            if (data.Length != length)
                throw new EndOfStreamException();

            return data;
        }

        private static byte[] readBytes(BinaryReader reader)
            => readExact(reader, readCount(reader, max_blob));

        private static void writeBytes(
            BinaryWriter writer, byte[] data)
        {
            writeCount(writer, data.Length, max_blob);
            writer.Write(data);
        }

        private static string readText(BinaryReader reader)
            => Encoding.UTF8.GetString(readBytes(reader));

        private static void writeText(
            BinaryWriter writer, string text)
            => writeBytes(writer, Encoding.UTF8.GetBytes(text));
    }
}
#endif
