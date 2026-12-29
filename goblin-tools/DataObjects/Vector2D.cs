namespace goblin_tools.DataObjects;

/// <summary>
/// Data object for a 2-dimensional vector.
/// </summary>
public readonly record struct Vector2D(float X, float Y)
{
    /// <summary>
    /// A vector with the points [0 1].
    /// </summary>
    public static readonly Vector2D Up = new(0f, 1f);

    /// <summary>
    /// A vector with the points [0 -1].
    /// </summary>
    public static readonly Vector2D Down = new(0f, -1f);

    /// <summary>
    /// A vector with the points [-1 0].
    /// </summary>
    public static readonly Vector2D Left = new(-1f, 0f);

    /// <summary>
    /// A vector with the points [1 0].
    /// </summary>
    public static readonly Vector2D Right = new(1f, 0f);

    /// <summary>
    /// A vector with the points [0 0].
    /// </summary>
    public static readonly Vector2D Zero = new(0f, 0f);
}
