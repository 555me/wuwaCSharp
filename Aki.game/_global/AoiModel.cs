using System;
using UnrealEngine;

public class AoiModel : ModelBase
{
	private Nullable MinCoordinateInternal;

	private Nullable MaxCoordinateInternal;

	private static AoiModel? _Instance;

	public Nullable MinCoordinate
	{
		get
		{
			return MinCoordinateInternal;
		}
		set
		{
			MinCoordinateInternal = value;
		}
	}

	public Nullable MaxCoordinate
	{
		get
		{
			return MaxCoordinateInternal;
		}
		set
		{
			MaxCoordinateInternal = value;
		}
	}

	public static AoiModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		MinCoordinateInternal = new FVector();
		MaxCoordinateInternal = new FVector();
		return true;
	}

	protected override bool OnClear()
	{
		MinCoordinateInternal = null;
		MaxCoordinateInternal = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	public static AoiModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AoiModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AoiModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
