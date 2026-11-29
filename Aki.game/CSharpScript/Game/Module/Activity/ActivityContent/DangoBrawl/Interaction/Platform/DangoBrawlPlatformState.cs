using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;

public class DangoBrawlPlatformState
{
	public sealed record PlatformTraits(FVector2D DragAnchorOffset, bool SupportsSticky);

	private readonly Dictionary<EInputPlatform, PlatformTraits> Table;

	public EInputPlatform Current { get; private set; }

	public PlatformTraits Traits
	{
		get
		{
			if (!Table.TryGetValue(Current, out PlatformTraits value))
			{
				return Table[EInputPlatform.Pc];
			}
			return value;
		}
	}

	public bool SupportsSticky => Traits.SupportsSticky;

	public FVector2D DragAnchorOffset(EDangoBrawlTemplateType templateType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Traits.DragAnchorOffset;
	}

	public DangoBrawlPlatformState()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Table = new Dictionary<EInputPlatform, PlatformTraits>
		{
			[EInputPlatform.Pc] = new PlatformTraits(new FVector2D(0f, 0f), SupportsSticky: true),
			[EInputPlatform.Mobile] = new PlatformTraits(new FVector2D(0f, 136f), SupportsSticky: false),
			[EInputPlatform.Gamepad] = new PlatformTraits(new FVector2D(0f, 0f), SupportsSticky: true)
		};
		Current = DetectPlatform();
	}

	public void Switch(EInputPlatform platform)
	{
		Current = platform;
	}

	public void UpdatePlatform()
	{
		EInputPlatform platform = DetectPlatform();
		Switch(platform);
	}

	private static EInputPlatform DetectPlatform()
	{
		if (Info.Instance.IsGamepadPlatform() || Info.Instance.IsInGamepad())
		{
			return EInputPlatform.Gamepad;
		}
		if (Info.Instance.IsMobilePlatform() || Info.Instance.IsMobileInputModel())
		{
			return EInputPlatform.Mobile;
		}
		return EInputPlatform.Pc;
	}
}
