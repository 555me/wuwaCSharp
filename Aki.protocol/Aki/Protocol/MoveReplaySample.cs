using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoveReplaySample : IMessage<MoveReplaySample>, IMessage, IEquatable<MoveReplaySample>, IDeepCloneable<MoveReplaySample>, IBufferMessage
{
	private static readonly MessageParser<MoveReplaySample> _parser = new MessageParser<MoveReplaySample>((Func<MoveReplaySample>)(() => new MoveReplaySample()));

	private UnknownFieldSet _unknownFields;

	public const int LinearVelocityFieldNumber = 1;

	private Vector linearVelocity_;

	public const int LocationFieldNumber = 2;

	private Vector location_;

	public const int RotationFieldNumber = 3;

	private Rotator rotation_;

	public const int MovementModeFieldNumber = 4;

	private int movementMode_;

	public const int TimeStampFieldNumber = 5;

	private float timeStamp_;

	public const int InputDirectionFieldNumber = 6;

	private int inputDirection_;

	public const int TagsFieldNumber = 7;

	private static readonly FieldCodec<GameplayTagData> _repeated_tags_codec = FieldCodec.ForMessage<GameplayTagData>(58u, GameplayTagData.Parser);

	private readonly RepeatedField<GameplayTagData> tags_ = new RepeatedField<GameplayTagData>();

	public const int RelativeMoveReplaySampleFieldNumber = 8;

	private RelativeMoveReplaySample relativeMoveReplaySample_;

	public const int ControllerPitchFieldNumber = 9;

	private float controllerPitch_;

	public const int TimeScaleFieldNumber = 10;

	private float timeScale_;

	public const int ServerTimeStampFieldNumber = 11;

	private long serverTimeStamp_;

	public const int RTTFieldNumber = 12;

	private int rTT_;

	public const int SlideForwardFieldNumber = 13;

	private Vector slideForward_;

	public const int MoveStateFieldNumber = 14;

	private int moveState_;

	public const int SkillIdFieldNumber = 15;

	private long skillId_;

	public const int TickIntervalFieldNumber = 16;

	private int tickInterval_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MoveReplaySample> Parser => _parser;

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
	public RepeatedField<GameplayTagData> Tags => tags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelativeMoveReplaySample RelativeMoveReplaySample
	{
		get
		{
			return relativeMoveReplaySample_;
		}
		set
		{
			relativeMoveReplaySample_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ControllerPitch
	{
		get
		{
			return controllerPitch_;
		}
		set
		{
			controllerPitch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TimeScale
	{
		get
		{
			return timeScale_;
		}
		set
		{
			timeScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ServerTimeStamp
	{
		get
		{
			return serverTimeStamp_;
		}
		set
		{
			serverTimeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RTT
	{
		get
		{
			return rTT_;
		}
		set
		{
			rTT_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector SlideForward
	{
		get
		{
			return slideForward_;
		}
		set
		{
			slideForward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoveState
	{
		get
		{
			return moveState_;
		}
		set
		{
			moveState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TickInterval
	{
		get
		{
			return tickInterval_;
		}
		set
		{
			tickInterval_ = value;
		}
	}

	public static MoveReplaySample Create()
	{
		return new MoveReplaySample();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveReplaySample()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveReplaySample(MoveReplaySample other)
		: this()
	{
		linearVelocity_ = ((other.linearVelocity_ != null) ? other.linearVelocity_.Clone() : null);
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		movementMode_ = other.movementMode_;
		timeStamp_ = other.timeStamp_;
		inputDirection_ = other.inputDirection_;
		tags_ = other.tags_.Clone();
		relativeMoveReplaySample_ = ((other.relativeMoveReplaySample_ != null) ? other.relativeMoveReplaySample_.Clone() : null);
		controllerPitch_ = other.controllerPitch_;
		timeScale_ = other.timeScale_;
		serverTimeStamp_ = other.serverTimeStamp_;
		rTT_ = other.rTT_;
		slideForward_ = ((other.slideForward_ != null) ? other.slideForward_.Clone() : null);
		moveState_ = other.moveState_;
		skillId_ = other.skillId_;
		tickInterval_ = other.tickInterval_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveReplaySample Clone()
	{
		return new MoveReplaySample(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoveReplaySample);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoveReplaySample other)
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
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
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
		if (!tags_.Equals(other.tags_))
		{
			return false;
		}
		if (!object.Equals(RelativeMoveReplaySample, other.RelativeMoveReplaySample))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ControllerPitch, other.ControllerPitch))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TimeScale, other.TimeScale))
		{
			return false;
		}
		if (ServerTimeStamp != other.ServerTimeStamp)
		{
			return false;
		}
		if (RTT != other.RTT)
		{
			return false;
		}
		if (!object.Equals(SlideForward, other.SlideForward))
		{
			return false;
		}
		if (MoveState != other.MoveState)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (TickInterval != other.TickInterval)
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
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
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
		num ^= ((object)tags_).GetHashCode();
		if (relativeMoveReplaySample_ != null)
		{
			num ^= RelativeMoveReplaySample.GetHashCode();
		}
		if (ControllerPitch != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ControllerPitch);
		}
		if (TimeScale != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TimeScale);
		}
		if (ServerTimeStamp != 0L)
		{
			num ^= ServerTimeStamp.GetHashCode();
		}
		if (RTT != 0)
		{
			num ^= RTT.GetHashCode();
		}
		if (slideForward_ != null)
		{
			num ^= SlideForward.GetHashCode();
		}
		if (MoveState != 0)
		{
			num ^= MoveState.GetHashCode();
		}
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (TickInterval != 0)
		{
			num ^= TickInterval.GetHashCode();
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
		if (location_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (MovementMode != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MovementMode);
		}
		if (TimeStamp != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(TimeStamp);
		}
		if (InputDirection != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(InputDirection);
		}
		tags_.WriteTo(ref output, _repeated_tags_codec);
		if (relativeMoveReplaySample_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)RelativeMoveReplaySample);
		}
		if (ControllerPitch != 0f)
		{
			output.WriteRawTag((byte)77);
			output.WriteFloat(ControllerPitch);
		}
		if (TimeScale != 0f)
		{
			output.WriteRawTag((byte)85);
			output.WriteFloat(TimeScale);
		}
		if (ServerTimeStamp != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(ServerTimeStamp);
		}
		if (RTT != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RTT);
		}
		if (slideForward_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)SlideForward);
		}
		if (MoveState != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(MoveState);
		}
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(SkillId);
		}
		if (TickInterval != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(TickInterval);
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
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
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
		num += tags_.CalculateSize(_repeated_tags_codec);
		if (relativeMoveReplaySample_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelativeMoveReplaySample);
		}
		if (ControllerPitch != 0f)
		{
			num += 5;
		}
		if (TimeScale != 0f)
		{
			num += 5;
		}
		if (ServerTimeStamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerTimeStamp);
		}
		if (RTT != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RTT);
		}
		if (slideForward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SlideForward);
		}
		if (MoveState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveState);
		}
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (TickInterval != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TickInterval);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoveReplaySample other)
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
		tags_.Add((IEnumerable<GameplayTagData>)other.tags_);
		if (other.relativeMoveReplaySample_ != null)
		{
			if (relativeMoveReplaySample_ == null)
			{
				RelativeMoveReplaySample = new RelativeMoveReplaySample();
			}
			RelativeMoveReplaySample.MergeFrom(other.RelativeMoveReplaySample);
		}
		if (other.ControllerPitch != 0f)
		{
			ControllerPitch = other.ControllerPitch;
		}
		if (other.TimeScale != 0f)
		{
			TimeScale = other.TimeScale;
		}
		if (other.ServerTimeStamp != 0L)
		{
			ServerTimeStamp = other.ServerTimeStamp;
		}
		if (other.RTT != 0)
		{
			RTT = other.RTT;
		}
		if (other.slideForward_ != null)
		{
			if (slideForward_ == null)
			{
				SlideForward = new Vector();
			}
			SlideForward.MergeFrom(other.SlideForward);
		}
		if (other.MoveState != 0)
		{
			MoveState = other.MoveState;
		}
		if (other.SkillId != 0L)
		{
			SkillId = other.SkillId;
		}
		if (other.TickInterval != 0)
		{
			TickInterval = other.TickInterval;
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
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 26u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 32u:
				MovementMode = input.ReadInt32();
				break;
			case 45u:
				TimeStamp = input.ReadFloat();
				break;
			case 48u:
				InputDirection = input.ReadInt32();
				break;
			case 58u:
				tags_.AddEntriesFrom(ref input, _repeated_tags_codec);
				break;
			case 66u:
				if (relativeMoveReplaySample_ == null)
				{
					RelativeMoveReplaySample = new RelativeMoveReplaySample();
				}
				input.ReadMessage((IMessage)(object)RelativeMoveReplaySample);
				break;
			case 77u:
				ControllerPitch = input.ReadFloat();
				break;
			case 85u:
				TimeScale = input.ReadFloat();
				break;
			case 88u:
				ServerTimeStamp = input.ReadInt64();
				break;
			case 96u:
				RTT = input.ReadInt32();
				break;
			case 106u:
				if (slideForward_ == null)
				{
					SlideForward = new Vector();
				}
				input.ReadMessage((IMessage)(object)SlideForward);
				break;
			case 112u:
				MoveState = input.ReadInt32();
				break;
			case 120u:
				SkillId = input.ReadInt64();
				break;
			case 128u:
				TickInterval = input.ReadInt32();
				break;
			}
		}
	}
}
