using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.Map.Misc;

namespace CSharpScript.Game.Module.Map.Base;

public abstract class MapComponent : IStaticVariableResetter
{
	private struct BooleanState
	{
		private bool HasValue;

		private bool Value;

		public bool IsDirty { get; private set; }

		public bool Get(bool defaultValue)
		{
			if (!HasValue)
			{
				return defaultValue;
			}
			IsDirty = false;
			return Value;
		}

		public void Set(bool value)
		{
			if (!HasValue || Value != value)
			{
				HasValue = true;
				Value = value;
				IsDirty = true;
			}
		}
	}

	private PropertyMap<OneOf<int, string>, OneOf<Vector2D, bool, int, string, float>>? PropertyMapInternal;

	private BooleanState EnableState;

	private BooleanState FirstEnableState;

	private BooleanState EnableTickState;

	private static int IncId;

	private int ComponentIdInternal;

	protected PropertyMap<OneOf<int, string>, OneOf<Vector2D, bool, int, string, float>> PropertyMap => PropertyMapInternal ?? (PropertyMapInternal = new PropertyMap<OneOf<int, string>, OneOf<Vector2D, bool, int, string, float>>());

	public int ComponentId
	{
		get
		{
			if (ComponentIdInternal == 0)
			{
				ComponentIdInternal = GenComponentId();
			}
			return ComponentIdInternal;
		}
		set
		{
			ComponentIdInternal = value;
		}
	}

	public OneOf<MapComponent, MapComponentContainer, MapEntity> Parent
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public MapEntity ParentEntity
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Parent.AsT3;
		}
	}

	public bool Enable
	{
		get
		{
			return EnableState.Get(defaultValue: false);
		}
		set
		{
			EnableState.Set(value);
			if (!EnableState.IsDirty)
			{
				return;
			}
			if (value)
			{
				if (FirstEnable)
				{
					FirstEnable = false;
					OnStart();
				}
				OnEnable();
			}
			else
			{
				OnDisable();
			}
		}
	}

	private bool FirstEnable
	{
		get
		{
			return FirstEnableState.Get(defaultValue: true);
		}
		set
		{
			FirstEnableState.Set(value);
		}
	}

	public bool EnableTick
	{
		get
		{
			return EnableTickState.Get(defaultValue: false);
		}
		private set
		{
			EnableTickState.Set(value);
		}
	}

	public abstract EMapComponent ComponentType { get; }

	static MapComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static int GenComponentId()
	{
		IncId++;
		return IncId;
	}

	public MapComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Parent = parent;
	}

	public void Remove()
	{
		OnRemove();
	}

	protected virtual void OnRemove()
	{
	}

	public void Add()
	{
		OnAdd();
	}

	protected virtual void OnAdd()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnDisable()
	{
	}

	public void Init()
	{
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public void Tick(float delta)
	{
		if (Enable && EnableTick)
		{
			OnTick(delta);
		}
	}

	protected virtual void OnTick(float delta)
	{
	}

	public void Update()
	{
		if (Enable)
		{
			OnUpdate();
		}
	}

	protected virtual void OnUpdate()
	{
	}

	protected void LogInfo(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		MapLogger.Info(author, message, pairs);
	}

	protected void LogWarn(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		MapLogger.Warn(author, message, pairs);
	}

	protected void LogError(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		MapLogger.Error(author, message, pairs);
	}

	public static void CreateStaticDefaultValue()
	{
		IncId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IncId = 0;
	}
}
