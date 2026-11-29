using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TExploreSkillInteractOptionUnion
{
	public TExploreSkillInteractOption Type { get; set; }

	public object Value { get; set; }

	public TExploreSkillInteractOptionUnion()
	{
		Type = TExploreSkillInteractOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExploreSkillArrowInteractPointT AsIExploreSkillArrowInteractPoint()
	{
		return As<IExploreSkillArrowInteractPointT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillArrowInteractPoint(IExploreSkillArrowInteractPointT _iexploreskillarrowinteractpoint)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillArrowInteractPoint,
			Value = _iexploreskillarrowinteractpoint
		};
	}

	public IExploreSkillCustomT AsIExploreSkillCustom()
	{
		return As<IExploreSkillCustomT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillCustom(IExploreSkillCustomT _iexploreskillcustom)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillCustom,
			Value = _iexploreskillcustom
		};
	}

	public IExploreSkillEavesdropT AsIExploreSkillEavesdrop()
	{
		return As<IExploreSkillEavesdropT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillEavesdrop(IExploreSkillEavesdropT _iexploreskilleavesdrop)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillEavesdrop,
			Value = _iexploreskilleavesdrop
		};
	}

	public IExploreSkillGraffitiPuzzleT AsIExploreSkillGraffitiPuzzle()
	{
		return As<IExploreSkillGraffitiPuzzleT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillGraffitiPuzzle(IExploreSkillGraffitiPuzzleT _iexploreskillgraffitipuzzle)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillGraffitiPuzzle,
			Value = _iexploreskillgraffitipuzzle
		};
	}

	public IExploreSkillLonelyDollPollutantT AsIExploreSkillLonelyDollPollutant()
	{
		return As<IExploreSkillLonelyDollPollutantT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillLonelyDollPollutant(IExploreSkillLonelyDollPollutantT _iexploreskilllonelydollpollutant)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillLonelyDollPollutant,
			Value = _iexploreskilllonelydollpollutant
		};
	}

	public IExploreSkillMechascoutDragT AsIExploreSkillMechascoutDrag()
	{
		return As<IExploreSkillMechascoutDragT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillMechascoutDrag(IExploreSkillMechascoutDragT _iexploreskillmechascoutdrag)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillMechascoutDrag,
			Value = _iexploreskillmechascoutdrag
		};
	}

	public IExploreSkillPullGiantT AsIExploreSkillPullGiant()
	{
		return As<IExploreSkillPullGiantT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillPullGiant(IExploreSkillPullGiantT _iexploreskillpullgiant)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillPullGiant,
			Value = _iexploreskillpullgiant
		};
	}

	public IExploreSkillPullStatueT AsIExploreSkillPullStatue()
	{
		return As<IExploreSkillPullStatueT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillPullStatue(IExploreSkillPullStatueT _iexploreskillpullstatue)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillPullStatue,
			Value = _iexploreskillpullstatue
		};
	}

	public IExploreSkillQuantumDiffusionT AsIExploreSkillQuantumDiffusion()
	{
		return As<IExploreSkillQuantumDiffusionT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillQuantumDiffusion(IExploreSkillQuantumDiffusionT _iexploreskillquantumdiffusion)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillQuantumDiffusion,
			Value = _iexploreskillquantumdiffusion
		};
	}

	public IExploreSkillRagDollCrushingRockT AsIExploreSkillRagDollCrushingRock()
	{
		return As<IExploreSkillRagDollCrushingRockT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillRagDollCrushingRock(IExploreSkillRagDollCrushingRockT _iexploreskillragdollcrushingrock)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillRagDollCrushingRock,
			Value = _iexploreskillragdollcrushingrock
		};
	}

	public IExploreSkillRagDollDestroySolidRockT AsIExploreSkillRagDollDestroySolidRock()
	{
		return As<IExploreSkillRagDollDestroySolidRockT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillRagDollDestroySolidRock(IExploreSkillRagDollDestroySolidRockT _iexploreskillragdolldestroysolidrock)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillRagDollDestroySolidRock,
			Value = _iexploreskillragdolldestroysolidrock
		};
	}

	public IExploreSkillStatueInteractPointT AsIExploreSkillStatueInteractPoint()
	{
		return As<IExploreSkillStatueInteractPointT>();
	}

	public static TExploreSkillInteractOptionUnion FromIExploreSkillStatueInteractPoint(IExploreSkillStatueInteractPointT _iexploreskillstatueinteractpoint)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IExploreSkillStatueInteractPoint,
			Value = _iexploreskillstatueinteractpoint
		};
	}

	public IFollowShooterInteractPointT AsIFollowShooterInteractPoint()
	{
		return As<IFollowShooterInteractPointT>();
	}

	public static TExploreSkillInteractOptionUnion FromIFollowShooterInteractPoint(IFollowShooterInteractPointT _ifollowshooterinteractpoint)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IFollowShooterInteractPoint,
			Value = _ifollowshooterinteractpoint
		};
	}

	public IFoxJumpInteractPointT AsIFoxJumpInteractPoint()
	{
		return As<IFoxJumpInteractPointT>();
	}

	public static TExploreSkillInteractOptionUnion FromIFoxJumpInteractPoint(IFoxJumpInteractPointT _ifoxjumpinteractpoint)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IFoxJumpInteractPoint,
			Value = _ifoxjumpinteractpoint
		};
	}

	public IMonsterSummonInteractPointT AsIMonsterSummonInteractPoint()
	{
		return As<IMonsterSummonInteractPointT>();
	}

	public static TExploreSkillInteractOptionUnion FromIMonsterSummonInteractPoint(IMonsterSummonInteractPointT _imonstersummoninteractpoint)
	{
		return new TExploreSkillInteractOptionUnion
		{
			Type = TExploreSkillInteractOption.IMonsterSummonInteractPoint,
			Value = _imonstersummoninteractpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TExploreSkillInteractOptionUnion _o)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TExploreSkillInteractOption.IExploreSkillArrowInteractPoint => IExploreSkillArrowInteractPoint.Pack(builder, _o.AsIExploreSkillArrowInteractPoint()).Value, 
			TExploreSkillInteractOption.IExploreSkillCustom => IExploreSkillCustom.Pack(builder, _o.AsIExploreSkillCustom()).Value, 
			TExploreSkillInteractOption.IExploreSkillEavesdrop => IExploreSkillEavesdrop.Pack(builder, _o.AsIExploreSkillEavesdrop()).Value, 
			TExploreSkillInteractOption.IExploreSkillGraffitiPuzzle => IExploreSkillGraffitiPuzzle.Pack(builder, _o.AsIExploreSkillGraffitiPuzzle()).Value, 
			TExploreSkillInteractOption.IExploreSkillLonelyDollPollutant => IExploreSkillLonelyDollPollutant.Pack(builder, _o.AsIExploreSkillLonelyDollPollutant()).Value, 
			TExploreSkillInteractOption.IExploreSkillMechascoutDrag => IExploreSkillMechascoutDrag.Pack(builder, _o.AsIExploreSkillMechascoutDrag()).Value, 
			TExploreSkillInteractOption.IExploreSkillPullGiant => IExploreSkillPullGiant.Pack(builder, _o.AsIExploreSkillPullGiant()).Value, 
			TExploreSkillInteractOption.IExploreSkillPullStatue => IExploreSkillPullStatue.Pack(builder, _o.AsIExploreSkillPullStatue()).Value, 
			TExploreSkillInteractOption.IExploreSkillQuantumDiffusion => IExploreSkillQuantumDiffusion.Pack(builder, _o.AsIExploreSkillQuantumDiffusion()).Value, 
			TExploreSkillInteractOption.IExploreSkillRagDollCrushingRock => IExploreSkillRagDollCrushingRock.Pack(builder, _o.AsIExploreSkillRagDollCrushingRock()).Value, 
			TExploreSkillInteractOption.IExploreSkillRagDollDestroySolidRock => IExploreSkillRagDollDestroySolidRock.Pack(builder, _o.AsIExploreSkillRagDollDestroySolidRock()).Value, 
			TExploreSkillInteractOption.IExploreSkillStatueInteractPoint => IExploreSkillStatueInteractPoint.Pack(builder, _o.AsIExploreSkillStatueInteractPoint()).Value, 
			TExploreSkillInteractOption.IFollowShooterInteractPoint => IFollowShooterInteractPoint.Pack(builder, _o.AsIFollowShooterInteractPoint()).Value, 
			TExploreSkillInteractOption.IFoxJumpInteractPoint => IFoxJumpInteractPoint.Pack(builder, _o.AsIFoxJumpInteractPoint()).Value, 
			TExploreSkillInteractOption.IMonsterSummonInteractPoint => IMonsterSummonInteractPoint.Pack(builder, _o.AsIMonsterSummonInteractPoint()).Value, 
			_ => 0, 
		};
	}
}
