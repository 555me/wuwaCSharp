using System;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public static class EncircleMapExtensions
{
	public static int[] GetColumnArray(this ref EncircleMap @this, int columnNumber)
	{
		return columnNumber switch
		{
			1 => @this.GetColumn1Array(), 
			2 => @this.GetColumn2Array(), 
			3 => @this.GetColumn3Array(), 
			4 => @this.GetColumn4Array(), 
			5 => @this.GetColumn5Array(), 
			6 => @this.GetColumn6Array(), 
			7 => @this.GetColumn7Array(), 
			8 => @this.GetColumn8Array(), 
			9 => @this.GetColumn9Array(), 
			10 => @this.GetColumn10Array(), 
			11 => @this.GetColumn11Array(), 
			_ => Array.Empty<int>(), 
		};
	}
}
