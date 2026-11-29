using System;

public class PlayCardInfo : IPlayCardInfo
{
	public int Value { get; set; }

	public int[] CardIdList { get; set; } = Array.Empty<int>();
}
