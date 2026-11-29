using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookFilterOpenData
{
	public List<int> SelectedOccupationIds = new List<int>();

	public Action<List<int>>? OnConfirm;
}
