using System;

namespace Sharphereal.AOTRedirector.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
public class RRIDAttribute : Attribute
{
	private int RRID;

	public RRIDAttribute(int RRID)
	{
		this.RRID = RRID;
	}
}
