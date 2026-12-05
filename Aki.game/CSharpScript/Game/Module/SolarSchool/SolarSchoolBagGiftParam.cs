using System;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolBagGiftParam
{
	public int RoleId { get; }

	public Func<int, int>? OnGiftSelected { get; }

	public Action? OnCancel { get; }

	public SolarSchoolBagGiftParam(int roleId, Func<int, int>? onGiftSelected, Action? onCancel)
	{
		RoleId = roleId;
		OnGiftSelected = onGiftSelected;
		OnCancel = onCancel;
	}
}
