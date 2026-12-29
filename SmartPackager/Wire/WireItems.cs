namespace SmartPackager;

/// <summary>Inline elements in a custom body. The caller supplies the count on
/// the wire. The list itself has no tag or identity, its elements share the caller's context.</summary>
public static class WireItems
{
    /// <summary>Charge the element budget and measure the contents. A fixed-size element needs no loop.</summary>
    public static int Items<T>(this ref MeasureContext context, List<T> values, WireCodec<T> codec,
        int maxCount = MeasureContext.MaxElements)
    {
        if (values.Count > maxCount) throw new InvalidDataException("Too many inline items.");
        context.Reserve(values.Count);
        int width = codec.FixedSize;
        if (width >= 0) return checked(values.Count * width);
        int size = 0;
        foreach (var value in values)
        {
            int length = codec.Measure(ref context, value);
            if (length < 0) throw new InvalidDataException("Negative codec size.");
            size = checked(size + length);
        }
        return size;
    }

    /// <summary>Charge the element budget even when packing straight into a caller-provided span.</summary>
    public static void Items<T>(this ref WireWriter writer, List<T> values, WireCodec<T> codec,
        int maxCount = MeasureContext.MaxElements)
    {
        if (values.Count > maxCount) throw new InvalidDataException("Too many inline items.");
        writer.Reserve(values.Count);
        foreach (var value in values) codec.Write(ref writer, value);
    }

    /// <summary>Fill an empty list. Validate count, available input and storage before growing the list.</summary>
    public static void Items<T>(this ref WireReader reader, List<T> destination, int count, WireCodec<T> codec)
    {
        if (destination.Count != 0) throw new ArgumentException("Expected an empty list.", nameof(destination));
        reader.ReserveCollection<T>(count, codec.MinimumSize);
        if (destination.Capacity < count) destination.Capacity = count;
        for (int i = 0; i < count; ++i) destination.Add(codec.Read(ref reader));
    }
}
