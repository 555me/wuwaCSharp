using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MovementInformation : IMessage<MovementInformation>, IMessage, IEquatable<MovementInformation>, IDeepCloneable<MovementInformation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LinearVelocityFieldNumber = 1;

	private Vector linearVelocity_;

	public const int AngularVelocityFieldNumber = 2;

	private Vector angularVelocity_;

	public const int LocationFieldNumber = 3;

	private Vector location_;

	public const int RotationFieldNumber = 4;

	private Rotator rotation_;

	public const int BSimulatedPhysicSleepFieldNumber = 5;

	private bool bSimulatedPhysicSleep_;

	public const int BRepPhysicsFieldNumber = 6;

	private bool bRepPhysics_;

	public const int MovementModeFieldNumber = 7;

	private int movementMode_;

	public const int TimeStampFieldNumber = 8;

	private float timeStamp_;

	public const int InputDirectionFieldNumber = 9;

	private int inputDirection_;

	public const int ResetMeshOffsetFieldNumber = 10;

	private bool resetMeshOffset_;

	public const int IsJumpFieldNumber = 11;

	private bool isJump_;

	public const int HorizontalJumpSpeedFieldNumber = 12;

	private float horizontalJumpSpeed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector LinearVelocity
	{
		get
		{
			return linearVelocity_;
		}
		set
		{
			linearVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector AngularVelocity
	{
		get
		{
			return angularVelocity_;
		}
		set
		{
			angularVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BSimulatedPhysicSleep
	{
		get
		{
			return bSimulatedPhysicSleep_;
		}
		set
		{
			bSimulatedPhysicSleep_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BRepPhysics
	{
		get
		{
			return bRepPhysics_;
		}
		set
		{
			bRepPhysics_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MovementMode
	{
		get
		{
			return movementMode_;
		}
		set
		{
			movementMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TimeStamp
	{
		get
		{
			return timeStamp_;
		}
		set
		{
			timeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InputDirection
	{
		get
		{
			return inputDirection_;
		}
		set
		{
			inputDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ResetMeshOffset
	{
		get
		{
			return resetMeshOffset_;
		}
		set
		{
			resetMeshOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsJump
	{
		get
		{
			return isJump_;
		}
		set
		{
			isJump_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HorizontalJumpSpeed
	{
		get
		{
			return horizontalJumpSpeed_;
		}
		set
		{
			horizontalJumpSpeed_ = value;
		}
	}

	public static MovementInformation Create()
	{
		return new MovementInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovementInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovementInformation(MovementInformation other)
		: this()
	{
		linearVelocity_ = ((other.linearVelocity_ != null) ? other.linearVelocity_.Clone() : null);
		angularVelocity_ = ((other.angularVelocity_ != null) ? other.angularVelocity_.Clone() : null);
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		bSimulatedPhysicSleep_ = other.bSimulatedPhysicSleep_;
		bRepPhysics_ = other.bRepPhysics_;
		movementMode_ = other.movementMode_;
		timeStamp_ = other.timeStamp_;
		inputDirection_ = other.inputDirection_;
		resetMeshOffset_ = other.resetMeshOffset_;
		isJump_ = other.isJump_;
		horizontalJumpSpeed_ = other.horizontalJumpSpeed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovementInformation Clone()
	{
		return new MovementInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MovementInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MovementInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(LinearVelocity, other.LinearVelocity))
		{
			return false;
		}
		if (!object.Equals(AngularVelocity, other.AngularVelocity))
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (BSimulatedPhysicSleep != other.BSimulatedPhysicSleep)
		{
			return false;
		}
		if (BRepPhysics != other.BRepPhysics)
		{
			return false;
		}
		if (MovementMode != other.MovementMode)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TimeStamp, other.TimeStamp))
		{
			return false;
		}
		if (InputDirection != other.InputDirection)
		{
			return false;
		}
		if (ResetMeshOffset != other.ResetMeshOffset)
		{
			return false;
		}
		if (IsJump != other.IsJump)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HorizontalJumpSpeed, other.HorizontalJumpSpeed))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (linearVelocity_ != null)
		{
			num ^= LinearVelocity.GetHashCode();
		}
		if (angularVelocity_ != null)
		{
			num ^= AngularVelocity.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (BSimulatedPhysicSleep)
		{
			num ^= BSimulatedPhysicSleep.GetHashCode();
		}
		if (BRepPhysics)
		{
			num ^= BRepPhysics.GetHashCode();
		}
		if (MovementMode != 0)
		{
			num ^= MovementMode.GetHashCode();
		}
		if (TimeStamp != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TimeStamp);
		}
		if (InputDirection != 0)
		{
			num ^= InputDirection.GetHashCode();
		}
		if (ResetMeshOffset)
		{
			num ^= ResetMeshOffset.GetHashCode();
		}
		if (IsJump)
		{
			num ^= IsJump.GetHashCode();
		}
		if (HorizontalJumpSpeed != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HorizontalJumpSpeed);
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (linearVelocity_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)LinearVelocity);
		}
		if (angularVelocity_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)AngularVelocity);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (BSimulatedPhysicSleep)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(BSimulatedPhysicSleep);
		}
		if (BRepPhysics)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(BRepPhysics);
		}
		if (MovementMode != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MovementMode);
		}
		if (TimeStamp != 0f)
		{
			output.WriteRawTag((byte)69);
			output.WriteFloat(TimeStamp);
		}
		if (InputDirection != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(InputDirection);
		}
		if (ResetMeshOffset)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(ResetMeshOffset);
		}
		if (IsJump)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsJump);
		}
		if (HorizontalJumpSpeed != 0f)
		{
			output.WriteRawTag((byte)101);
			output.WriteFloat(HorizontalJumpSpeed);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (linearVelocity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LinearVelocity);
		}
		if (angularVelocity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AngularVelocity);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (BSimulatedPhysicSleep)
		{
			num += 2;
		}
		if (BRepPhysics)
		{
			num += 2;
		}
		if (MovementMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MovementMode);
		}
		if (TimeStamp != 0f)
		{
			num += 5;
		}
		if (InputDirection != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InputDirection);
		}
		if (ResetMeshOffset)
		{
			num += 2;
		}
		if (IsJump)
		{
			num += 2;
		}
		if (HorizontalJumpSpeed != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MovementInformation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.linearVelocity_ != null)
		{
			if (linearVelocity_ == null)
			{
				LinearVelocity = new Vector();
			}
			LinearVelocity.MergeFrom(other.LinearVelocity);
		}
		if (other.angularVelocity_ != null)
		{
			if (angularVelocity_ == null)
			{
				AngularVelocity = new Vector();
			}
			AngularVelocity.MergeFrom(other.AngularVelocity);
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.BSimulatedPhysicSleep)
		{
			BSimulatedPhysicSleep = other.BSimulatedPhysicSleep;
		}
		if (other.BRepPhysics)
		{
			BRepPhysics = other.BRepPhysics;
		}
		if (other.MovementMode != 0)
		{
			MovementMode = other.MovementMode;
		}
		if (other.TimeStamp != 0f)
		{
			TimeStamp = other.TimeStamp;
		}
		if (other.InputDirection != 0)
		{
			InputDirection = other.InputDirection;
		}
		if (other.ResetMeshOffset)
		{
			ResetMeshOffset = other.ResetMeshOffset;
		}
		if (other.IsJump)
		{
			IsJump = other.IsJump;
		}
		if (other.HorizontalJumpSpeed != 0f)
		{
			HorizontalJumpSpeed = other.HorizontalJumpSpeed;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				if (linearVelocity_ == null)
				{
					LinearVelocity = new Vector();
				}
				input.ReadMessage((IMessage)(object)LinearVelocity);
				break;
			case 18u:
				if (angularVelocity_ == null)
				{
					AngularVelocity = new Vector();
				}
				input.ReadMessage((IMessage)(object)AngularVelocity);
				break;
			case 26u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 34u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 40u:
				BSimulatedPhysicSleep = input.ReadBool();
				break;
			case 48u:
				BRepPhysics = input.ReadBool();
				break;
			case 56u:
				MovementMode = input.ReadInt32();
				break;
			case 69u:
				TimeStamp = input.ReadFloat();
				break;
			case 72u:
				InputDirection = input.ReadInt32();
				break;
			case 80u:
				ResetMeshOffset = input.ReadBool();
				break;
			case 88u:
				IsJump = input.ReadBool();
				break;
			case 101u:
				HorizontalJumpSpeed = input.ReadFloat();
				break;
			}
		}
	}
}
