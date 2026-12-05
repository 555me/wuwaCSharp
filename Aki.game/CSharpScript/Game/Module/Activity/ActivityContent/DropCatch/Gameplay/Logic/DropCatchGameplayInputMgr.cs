using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayInputMgr(IGameplayLogicContext context) : DropCatchGameplayBaseMgr(context)
{
	private readonly Dictionary<EDropCatchGameplayInputChannel, DropCatchGameplayInput<EDropCatchRoleDirection>> Channels = new Dictionary<EDropCatchGameplayInputChannel, DropCatchGameplayInput<EDropCatchRoleDirection>>();

	private float CommandMoveRemainingTime;

	public override void Init()
	{
		Reset();
		RegisterAllChannels();
	}

	public void Reset()
	{
		UnregisterAllChannels();
	}

	public void Set(EDropCatchGameplayInputChannel channel, EDropCatchGameplayInputSource source, EDropCatchRoleDirection value)
	{
		if (!Channels.TryGetValue(channel, out DropCatchGameplayInput<EDropCatchRoleDirection> value2))
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "InputChannel未注册", new ReadOnlySpan<(string, object)>(("channel:", (object)channel)));
		}
		else
		{
			value2.Set(source, value);
		}
	}

	public EDropCatchRoleDirection Get(EDropCatchGameplayInputChannel channel, EDropCatchRoleDirection fallback)
	{
		if (!Channels.TryGetValue(channel, out DropCatchGameplayInput<EDropCatchRoleDirection> value))
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "InputChannel未注册", new ReadOnlySpan<(string, object)>(("channel:", (object)channel)));
			return fallback;
		}
		return value.Get(fallback);
	}

	public void Delete(EDropCatchGameplayInputChannel channel, EDropCatchGameplayInputSource source)
	{
		if (!Channels.TryGetValue(channel, out DropCatchGameplayInput<EDropCatchRoleDirection> value))
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "InputChannel未注册", new ReadOnlySpan<(string, object)>(("channel:", (object)channel)));
		}
		else
		{
			value.Delete(source);
		}
	}

	public override void Destroy()
	{
		UnregisterAllChannels();
	}

	private void RegisterAllChannels()
	{
		RegisterChannel(EDropCatchGameplayInputChannel.MoveDirection);
	}

	private void UnregisterAllChannels()
	{
		UnregisterChannel(EDropCatchGameplayInputChannel.MoveDirection);
	}

	private void RegisterChannel(EDropCatchGameplayInputChannel channel)
	{
		DropCatchGameplayInput<EDropCatchRoleDirection> input = new DropCatchGameplayInput<EDropCatchRoleDirection>();
		input.Init((EDropCatchGameplayInputSource? source) =>
		{
			if (!source.HasValue)
			{
				Context.GetProxy().GetGameplayView()?.GetJoystickView()?.SetHandleByDirection(EDropCatchRoleDirection.None);
			}
			else if (source == EDropCatchGameplayInputSource.Command)
			{
				Context.GetProxy().GetGameplayView()?.GetJoystickView()?.SetHandleByDirection(input.Get(EDropCatchRoleDirection.None));
			}
		});
		if (Channels.ContainsKey(channel))
		{
			Channels[channel] = input;
		}
		else
		{
			Channels.Add(channel, input);
		}
	}

	private void UnregisterChannel(EDropCatchGameplayInputChannel channel)
	{
		Channels.Remove(channel);
	}

	public override void OnReadyTick(float deltaTime)
	{
		if (Channels.TryGetValue(EDropCatchGameplayInputChannel.MoveDirection, out DropCatchGameplayInput<EDropCatchRoleDirection> value))
		{
			value.OnTick();
		}
	}

	public override void OnTick(float deltaTime)
	{
		foreach (DropCatchGameplayInput<EDropCatchRoleDirection> value in Channels.Values)
		{
			value.OnTick();
		}
		if (CommandMoveRemainingTime > 0f)
		{
			CommandMoveRemainingTime -= deltaTime;
			if (CommandMoveRemainingTime <= 0f)
			{
				ClearCommandMoveDirection();
			}
		}
	}

	public void SetMoveDirectionCommand(EDropCatchRoleDirection direction, float duration)
	{
		CommandMoveRemainingTime = duration * (float)TimeUtil.Instance.InverseMillisecond;
		Set(EDropCatchGameplayInputChannel.MoveDirection, EDropCatchGameplayInputSource.Command, direction);
	}

	private void ClearCommandMoveDirection()
	{
		CommandMoveRemainingTime = 0f;
		Delete(EDropCatchGameplayInputChannel.MoveDirection, EDropCatchGameplayInputSource.Command);
	}
}
