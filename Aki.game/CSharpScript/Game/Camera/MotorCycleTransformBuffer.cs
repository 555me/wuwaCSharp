using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class MotorCycleTransformBuffer : IPlayerTransformBuffer
{
	private const int MOTORCYCLE_BUFFER_OUT_TIME = 1;

	private const float PLAYER_SOCKET_BUFFER_TIME = 0.5f;

	[StaticVariableRuleIgnore]
	private static readonly int[] LerpTimeTagList = new int[1] { GameplayTagDefine.EGameplayTagId["功能.第一人称.隐藏头部"] };

	public FightCameraLogicComponent? Camera;

	private bool IsStartPlayerLocationBuffer;

	private float PlayerLocationBufferTime;

	private float PlayerLocationBufferDistance;

	private readonly Vector PlayerLocationBufferStartLocation = Vector.Create();

	private readonly Vector PlayerLocationBufferStartLocationDirect = Vector.Create();

	private FName BufferStartSocket = FNameUtil.EMPTY;

	private FName BufferEndSocket = FNameUtil.EMPTY;

	private bool IsStartPlayerSocketBuffer;

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	public void Init(FightCameraLogicComponent camera)
	{
		Camera = camera;
	}

	public bool IsValid()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		BaseVehiclePerformComponent baseVehiclePerformComponent = Camera?.BaseVehiclePerformComponent;
		if ((baseVehiclePerformComponent == null || !((EntityComponent)baseVehiclePerformComponent).Valid || (int)baseVehiclePerformComponent.VehicleType != 5) && !IsCurrentBufferPlayerLocation())
		{
			return IsCurrentBufferPlayerSocket();
		}
		return true;
	}

	public bool IsNeedBufferPlayerLocation()
	{
		if (Camera == null)
		{
			return false;
		}
		return Camera.LastFrameAttachToVehicle != Camera.AttachToVehicle;
	}

	private bool IsNeedBufferPlayerSocket()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (Camera != null)
		{
			VehicleAnimationComponent? vehicleAnimationComponent = Camera.VehicleAnimationComponent;
			if (vehicleAnimationComponent != null && ((EntityComponent)vehicleAnimationComponent).Valid)
			{
				return !Camera.LastFrameCameraArmLocationSocketName.Equals(Camera.CameraArmLocationSocketName);
			}
		}
		return false;
	}

	private bool IsCurrentBufferPlayerLocation()
	{
		if (!IsStartPlayerLocationBuffer)
		{
			return IsNeedBufferPlayerLocation();
		}
		return true;
	}

	private bool IsCurrentBufferPlayerSocket()
	{
		if (!IsStartPlayerSocketBuffer)
		{
			return IsNeedBufferPlayerSocket();
		}
		return true;
	}

	public void BufferPlayerLocation(float second, Vector outPlayerLocation)
	{
		if ((!IsCurrentBufferPlayerLocation() || !BufferPlayerLocationInternal(second, outPlayerLocation)) && IsCurrentBufferPlayerSocket())
		{
			BufferPlayerSocket(second, outPlayerLocation);
		}
	}

	private bool BufferPlayerLocationInternal(float second, Vector outPlayerLocation)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (Camera == null)
		{
			return false;
		}
		if (Camera.AttachToVehicle)
		{
			return true;
		}
		if (IsNeedBufferPlayerLocation())
		{
			IsStartPlayerLocationBuffer = true;
			PlayerLocationBufferTime = 0f;
			PlayerLocationBufferStartLocation.DeepCopy(Camera.LastFramePlayerLocation);
			VehicleAnimationComponent? vehicleAnimationComponent = Camera.VehicleAnimationComponent;
			if (vehicleAnimationComponent != null && ((EntityComponent)vehicleAnimationComponent).Valid)
			{
				Camera.VehicleAnimationComponent.GetCameraPosition(TempVector3, VehicleAnimationComponent.SeatProp01);
			}
			else
			{
				TempVector3.DeepCopy(Camera.PlayerLocation);
			}
			Camera.GetPlayerLocation(TempVector2);
			TempVector3.Subtraction(TempVector2, PlayerLocationBufferStartLocationDirect);
			PlayerLocationBufferDistance = (float)PlayerLocationBufferStartLocationDirect.Size();
			PlayerLocationBufferStartLocationDirect.Normalize(9.99999993922529E-09);
		}
		PlayerLocationBufferTime += second;
		float lerpTime = GetLerpTime();
		float num = ((lerpTime > 0f) ? MathUtils.Instance.Clamp(PlayerLocationBufferTime / lerpTime, 0f, 1f) : 1f);
		IsStartPlayerLocationBuffer = num < 1f;
		TempVector.DeepCopy(PlayerLocationBufferStartLocationDirect);
		TempVector.MultiplyEqual((double)(PlayerLocationBufferDistance * (1f - num)));
		outPlayerLocation.AdditionEqual(TempVector);
		return true;
	}

	private void BufferPlayerSocket(float second, Vector outPlayerLocation)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (Camera == null)
		{
			return;
		}
		VehicleAnimationComponent? vehicleAnimationComponent = Camera.VehicleAnimationComponent;
		if (vehicleAnimationComponent == null || !((EntityComponent)vehicleAnimationComponent).Valid)
		{
			return;
		}
		bool flag = IsNeedBufferPlayerSocket();
		if (IsNeedBufferPlayerSocket() || IsStartPlayerSocketBuffer)
		{
			if (flag)
			{
				IsStartPlayerSocketBuffer = true;
				PlayerLocationBufferTime = 0f;
				BufferStartSocket = Camera.LastFrameCameraArmLocationSocketName;
				BufferEndSocket = Camera.CameraArmLocationSocketName;
			}
			Camera.VehicleAnimationComponent.GetCameraPosition(TempVector, BufferStartSocket);
			Camera.VehicleAnimationComponent.GetCameraPosition(TempVector2, BufferEndSocket);
			PlayerLocationBufferTime += second;
			float playerSocketBufferTime = GetPlayerSocketBufferTime();
			float num = ((playerSocketBufferTime > 0f) ? MathUtils.Instance.Clamp(PlayerLocationBufferTime / playerSocketBufferTime, 0f, 1f) : 1f);
			IsStartPlayerSocketBuffer = num < 1f;
			Vector.Lerp(TempVector, TempVector2, (double)num, outPlayerLocation);
		}
	}

	public void StopBufferPlayerLocation()
	{
		IsStartPlayerLocationBuffer = false;
	}

	private float GetLerpTime()
	{
		if (Camera.ContainsAnyTag(LerpTimeTagList) && Camera.Fading)
		{
			return Camera.FadeDuration;
		}
		return 1f;
	}

	private float GetPlayerSocketBufferTime()
	{
		if (Camera.ContainsAnyTag(LerpTimeTagList) && Camera.Fading)
		{
			return Camera.FadeDuration;
		}
		return 0.5f;
	}

	public MotorCycleTransformBuffer()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
	}
}
