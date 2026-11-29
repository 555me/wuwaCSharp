using System.Collections.Generic;

public class MarqueeDataEx
{
	public int id;

	public List<MarqueeContent>? contents;

	public int timeInterval;

	public int times;

	public double startTimeMs;

	public double endTimeMs;

	public List<string>? whiteList;

	public List<int>? platform;

	public List<string>? channel;
}
