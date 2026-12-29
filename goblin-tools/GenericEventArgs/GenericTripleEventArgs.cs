namespace goblin_tools.GenericEventArgs
{
    /// <summary>
    /// Generic arguments package for sending information during application events
    /// that require 3 discrete bits of data.
    /// </summary>
    /// <param name="arg1">the first data object supplied when the event was thrown.</param>
    /// <param name="arg2">the second data object supplied when the event was thrown.</param>
    /// <param name="arg3">the third data object supplied when the event was thrown.</param>
    public class GenericTripleEventArgs<T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3) : EventArgs
    {
        /// <summary>
        /// Gets the first data object supplied when the event was thrown.
        /// </summary>
        public T1 Arg1 { get; init; } = arg1;

        /// <summary>
        /// Gets the second data object supplied when the event was thrown.
        /// </summary>
        public T2 Arg2 { get; init; } = arg2;

        /// <summary>
        /// Gets the third data object supplied when the event was thrown.
        /// </summary>
        public T3 Arg3 { get; init; } = arg3;
    }
}