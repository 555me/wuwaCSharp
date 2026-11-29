using System;
using Aki.TDConfigMgr.Component;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IDecorationFollowerConfig
{
	bool IsLoaded { get; }

	bool NeedExternalPerformanceControl { get; }

	void ApplyRawConfig(IFollowDecorationChairConfig config);

	void Load(Action onLoaded);
}
