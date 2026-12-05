using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item.ShieldFSM;

public class DangoBrawlShieldAnimator
{
	private const string SeqStart = "ShieldStart";

	private const string SeqClose = "ShieldClose";

	private const string SeqUp = "ShieldUp";

	private const string SeqDown = "ShieldDown";

	private readonly LevelSequencePlayer Player;

	private readonly UUIItem? PanelShield;

	private readonly UUIText? TxtShield;

	private readonly int Delay;

	private int Current;

	private int Target;

	private EShieldAnimState State;

	private double AnimStartTime;

	private string? PlayingSeqName;

	public DangoBrawlShieldAnimator(UUIItem sequenceOwner, UUIItem? panelShield, UUIText? txtShield, int delay)
	{
		Player = new LevelSequencePlayer(sequenceOwner);
		Player.BindSequenceCloseEvent(OnSeqEnd);
		PanelShield = panelShield;
		TxtShield = txtShield;
		Delay = delay;
	}

	public void Init(int shield)
	{
		Current = (Target = shield);
		State = EShieldAnimState.Idle;
		PlayingSeqName = null;
		UUIText? txtShield = TxtShield;
		if (txtShield != null)
		{
			txtShield.SetText($"{shield}", true);
		}
		UUIItem? panelShield = PanelShield;
		if (panelShield != null)
		{
			panelShield.SetUIActive(shield != 0);
		}
	}

	public void SetShield(int shield)
	{
		Target = shield;
		UUIText? txtShield = TxtShield;
		if (txtShield != null)
		{
			txtShield.SetText($"{shield}", true);
		}
		Drive();
	}

	public void Tick()
	{
		Drive();
	}

	public void Clear()
	{
		Player.Clear();
	}

	private void Drive()
	{
		if (Target == Current)
		{
			return;
		}
		double now = Time.Instance.Now;
		EShieldAnimState eShieldAnimState = Decide(Current, Target);
		switch (State)
		{
		case EShieldAnimState.Idle:
			Play(eShieldAnimState, now);
			break;
		case EShieldAnimState.Up:
		case EShieldAnimState.Down:
			if (eShieldAnimState == State)
			{
				Current = Target;
			}
			else
			{
				Play(eShieldAnimState, now);
			}
			break;
		case EShieldAnimState.Start:
			if (eShieldAnimState == EShieldAnimState.Close)
			{
				if (now - AnimStartTime >= (double)Delay)
				{
					Play(EShieldAnimState.Close, now);
				}
			}
			else
			{
				Current = Target;
			}
			break;
		case EShieldAnimState.Close:
			if (now - AnimStartTime >= (double)Delay)
			{
				Play(eShieldAnimState, now);
			}
			break;
		}
	}

	private void Play(EShieldAnimState next, double now)
	{
		if (PlayingSeqName != null)
		{
			Player.StopSequenceByKey(PlayingSeqName);
		}
		State = next;
		Current = ((next != EShieldAnimState.Close) ? Target : 0);
		if (next == EShieldAnimState.Start || next == EShieldAnimState.Close)
		{
			AnimStartTime = now;
		}
		if (next == EShieldAnimState.Start)
		{
			UUIItem? panelShield = PanelShield;
			if (panelShield != null)
			{
				panelShield.SetUIActive(true);
			}
		}
		PlayingSeqName = SeqName(next);
		Player.PlaySequencePurely(PlayingSeqName);
	}

	private void OnSeqEnd(string sequenceName)
	{
		if (sequenceName != PlayingSeqName)
		{
			return;
		}
		PlayingSeqName = null;
		if (State == EShieldAnimState.Close)
		{
			UUIItem? panelShield = PanelShield;
			if (panelShield != null)
			{
				panelShield.SetUIActive(false);
			}
		}
		State = EShieldAnimState.Idle;
		Drive();
	}

	private static EShieldAnimState Decide(int current, int target)
	{
		if (current == 0)
		{
			return EShieldAnimState.Start;
		}
		if (target == 0)
		{
			return EShieldAnimState.Close;
		}
		if (target <= current)
		{
			return EShieldAnimState.Down;
		}
		return EShieldAnimState.Up;
	}

	private static string SeqName(EShieldAnimState state)
	{
		return state switch
		{
			EShieldAnimState.Start => "ShieldStart", 
			EShieldAnimState.Close => "ShieldClose", 
			EShieldAnimState.Up => "ShieldUp", 
			EShieldAnimState.Down => "ShieldDown", 
			_ => "", 
		};
	}
}
