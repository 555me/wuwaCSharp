using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RollBlockGamePlayPbInfo : IMessage<RollBlockGamePlayPbInfo>, IMessage, IEquatable<RollBlockGamePlayPbInfo>, IDeepCloneable<RollBlockGamePlayPbInfo>, IBufferMessage
{
	private static readonly MessageParser<RollBlockGamePlayPbInfo> _parser = new MessageParser<RollBlockGamePlayPbInfo>((Func<RollBlockGamePlayPbInfo>)(() => new RollBlockGamePlayPbInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private int incId_;

	public const int GroupIdFieldNumber = 2;

	private int groupId_;

	public const int DifficultyFieldNumber = 3;

	private int difficulty_;

	public const int IsMainControlFieldNumber = 4;

	private bool isMainControl_;

	public const int InitVisibleEntityIdsFieldNumber = 5;

	private static readonly FieldCodec<long> _repeated_initVisibleEntityIds_codec = FieldCodec.ForInt64(42u);

	private readonly RepeatedField<long> initVisibleEntityIds_ = new RepeatedField<long>();

	public const int PositionFieldNumber = 6;

	private Vector position_;

	public const int RotationFieldNumber = 7;

	private Vector rotation_;

	public const int AvailableInputsFieldNumber = 8;

	private static readonly FieldCodec<RbInput> _repeated_availableInputs_codec = FieldCodec.ForMessage<RbInput>(66u, RbInput.Parser);

	private readonly RepeatedField<RbInput> availableInputs_ = new RepeatedField<RbInput>();

	public const int GridSizeXFieldNumber = 9;

	private int gridSizeX_;

	public const int GridSizeYFieldNumber = 10;

	private int gridSizeY_;

	public const int ShowHintErrorInputCountFieldNumber = 11;

	private int showHintErrorInputCount_;

	public const int SubCameraTagFieldNumber = 12;

	private int subCameraTag_;

	public const int TotalDifficultyCountFieldNumber = 13;

	private int totalDifficultyCount_;

	public const int ReadyDelaySecondFieldNumber = 14;

	private float readyDelaySecond_;

	public const int InitInvisibleEntityIdsFieldNumber = 15;

	private static readonly FieldCodec<long> _repeated_initInvisibleEntityIds_codec = FieldCodec.ForInt64(122u);

	private readonly RepeatedField<long> initInvisibleEntityIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RollBlockGamePlayPbInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupId
	{
		get
		{
			return groupId_;
		}
		set
		{
			groupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Difficulty
	{
		get
		{
			return difficulty_;
		}
		set
		{
			difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsMainControl
	{
		get
		{
			return isMainControl_;
		}
		set
		{
			isMainControl_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> InitVisibleEntityIds => initVisibleEntityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Position
	{
		get
		{
			return position_;
		}
		set
		{
			position_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Rotation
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
	public RepeatedField<RbInput> AvailableInputs => availableInputs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GridSizeX
	{
		get
		{
			return gridSizeX_;
		}
		set
		{
			gridSizeX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GridSizeY
	{
		get
		{
			return gridSizeY_;
		}
		set
		{
			gridSizeY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShowHintErrorInputCount
	{
		get
		{
			return showHintErrorInputCount_;
		}
		set
		{
			showHintErrorInputCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubCameraTag
	{
		get
		{
			return subCameraTag_;
		}
		set
		{
			subCameraTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalDifficultyCount
	{
		get
		{
			return totalDifficultyCount_;
		}
		set
		{
			totalDifficultyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ReadyDelaySecond
	{
		get
		{
			return readyDelaySecond_;
		}
		set
		{
			readyDelaySecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> InitInvisibleEntityIds => initInvisibleEntityIds_;

	public static RollBlockGamePlayPbInfo Create()
	{
		return new RollBlockGamePlayPbInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayPbInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayPbInfo(RollBlockGamePlayPbInfo other)
		: this()
	{
		incId_ = other.incId_;
		groupId_ = other.groupId_;
		difficulty_ = other.difficulty_;
		isMainControl_ = other.isMainControl_;
		initVisibleEntityIds_ = other.initVisibleEntityIds_.Clone();
		position_ = ((other.position_ != null) ? other.position_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		availableInputs_ = other.availableInputs_.Clone();
		gridSizeX_ = other.gridSizeX_;
		gridSizeY_ = other.gridSizeY_;
		showHintErrorInputCount_ = other.showHintErrorInputCount_;
		subCameraTag_ = other.subCameraTag_;
		totalDifficultyCount_ = other.totalDifficultyCount_;
		readyDelaySecond_ = other.readyDelaySecond_;
		initInvisibleEntityIds_ = other.initInvisibleEntityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayPbInfo Clone()
	{
		return new RollBlockGamePlayPbInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RollBlockGamePlayPbInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RollBlockGamePlayPbInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (GroupId != other.GroupId)
		{
			return false;
		}
		if (Difficulty != other.Difficulty)
		{
			return false;
		}
		if (IsMainControl != other.IsMainControl)
		{
			return false;
		}
		if (!initVisibleEntityIds_.Equals(other.initVisibleEntityIds_))
		{
			return false;
		}
		if (!object.Equals(Position, other.Position))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!availableInputs_.Equals(other.availableInputs_))
		{
			return false;
		}
		if (GridSizeX != other.GridSizeX)
		{
			return false;
		}
		if (GridSizeY != other.GridSizeY)
		{
			return false;
		}
		if (ShowHintErrorInputCount != other.ShowHintErrorInputCount)
		{
			return false;
		}
		if (SubCameraTag != other.SubCameraTag)
		{
			return false;
		}
		if (TotalDifficultyCount != other.TotalDifficultyCount)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ReadyDelaySecond, other.ReadyDelaySecond))
		{
			return false;
		}
		if (!initInvisibleEntityIds_.Equals(other.initInvisibleEntityIds_))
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (IsMainControl)
		{
			num ^= IsMainControl.GetHashCode();
		}
		num ^= ((object)initVisibleEntityIds_).GetHashCode();
		if (position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		num ^= ((object)availableInputs_).GetHashCode();
		if (GridSizeX != 0)
		{
			num ^= GridSizeX.GetHashCode();
		}
		if (GridSizeY != 0)
		{
			num ^= GridSizeY.GetHashCode();
		}
		if (ShowHintErrorInputCount != 0)
		{
			num ^= ShowHintErrorInputCount.GetHashCode();
		}
		if (SubCameraTag != 0)
		{
			num ^= SubCameraTag.GetHashCode();
		}
		if (TotalDifficultyCount != 0)
		{
			num ^= TotalDifficultyCount.GetHashCode();
		}
		if (ReadyDelaySecond != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ReadyDelaySecond);
		}
		num ^= ((object)initInvisibleEntityIds_).GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncId);
		}
		if (GroupId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(GroupId);
		}
		if (Difficulty != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Difficulty);
		}
		if (IsMainControl)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsMainControl);
		}
		initVisibleEntityIds_.WriteTo(ref output, _repeated_initVisibleEntityIds_codec);
		if (position_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		availableInputs_.WriteTo(ref output, _repeated_availableInputs_codec);
		if (GridSizeX != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(GridSizeX);
		}
		if (GridSizeY != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(GridSizeY);
		}
		if (ShowHintErrorInputCount != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ShowHintErrorInputCount);
		}
		if (SubCameraTag != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(SubCameraTag);
		}
		if (TotalDifficultyCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TotalDifficultyCount);
		}
		if (ReadyDelaySecond != 0f)
		{
			output.WriteRawTag((byte)117);
			output.WriteFloat(ReadyDelaySecond);
		}
		initInvisibleEntityIds_.WriteTo(ref output, _repeated_initInvisibleEntityIds_codec);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (IsMainControl)
		{
			num += 2;
		}
		num += initVisibleEntityIds_.CalculateSize(_repeated_initVisibleEntityIds_codec);
		if (position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		num += availableInputs_.CalculateSize(_repeated_availableInputs_codec);
		if (GridSizeX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridSizeX);
		}
		if (GridSizeY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridSizeY);
		}
		if (ShowHintErrorInputCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowHintErrorInputCount);
		}
		if (SubCameraTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubCameraTag);
		}
		if (TotalDifficultyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDifficultyCount);
		}
		if (ReadyDelaySecond != 0f)
		{
			num += 5;
		}
		num += initInvisibleEntityIds_.CalculateSize(_repeated_initInvisibleEntityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RollBlockGamePlayPbInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.GroupId != 0)
		{
			GroupId = other.GroupId;
		}
		if (other.Difficulty != 0)
		{
			Difficulty = other.Difficulty;
		}
		if (other.IsMainControl)
		{
			IsMainControl = other.IsMainControl;
		}
		initVisibleEntityIds_.Add((IEnumerable<long>)other.initVisibleEntityIds_);
		if (other.position_ != null)
		{
			if (position_ == null)
			{
				Position = new Vector();
			}
			Position.MergeFrom(other.Position);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Vector();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		availableInputs_.Add((IEnumerable<RbInput>)other.availableInputs_);
		if (other.GridSizeX != 0)
		{
			GridSizeX = other.GridSizeX;
		}
		if (other.GridSizeY != 0)
		{
			GridSizeY = other.GridSizeY;
		}
		if (other.ShowHintErrorInputCount != 0)
		{
			ShowHintErrorInputCount = other.ShowHintErrorInputCount;
		}
		if (other.SubCameraTag != 0)
		{
			SubCameraTag = other.SubCameraTag;
		}
		if (other.TotalDifficultyCount != 0)
		{
			TotalDifficultyCount = other.TotalDifficultyCount;
		}
		if (other.ReadyDelaySecond != 0f)
		{
			ReadyDelaySecond = other.ReadyDelaySecond;
		}
		initInvisibleEntityIds_.Add((IEnumerable<long>)other.initInvisibleEntityIds_);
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
			case 8u:
				IncId = input.ReadInt32();
				break;
			case 16u:
				GroupId = input.ReadInt32();
				break;
			case 24u:
				Difficulty = input.ReadInt32();
				break;
			case 32u:
				IsMainControl = input.ReadBool();
				break;
			case 40u:
			case 42u:
				initVisibleEntityIds_.AddEntriesFrom(ref input, _repeated_initVisibleEntityIds_codec);
				break;
			case 50u:
				if (position_ == null)
				{
					Position = new Vector();
				}
				input.ReadMessage((IMessage)(object)Position);
				break;
			case 58u:
				if (rotation_ == null)
				{
					Rotation = new Vector();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 66u:
				availableInputs_.AddEntriesFrom(ref input, _repeated_availableInputs_codec);
				break;
			case 72u:
				GridSizeX = input.ReadInt32();
				break;
			case 80u:
				GridSizeY = input.ReadInt32();
				break;
			case 88u:
				ShowHintErrorInputCount = input.ReadInt32();
				break;
			case 96u:
				SubCameraTag = input.ReadInt32();
				break;
			case 104u:
				TotalDifficultyCount = input.ReadInt32();
				break;
			case 117u:
				ReadyDelaySecond = input.ReadFloat();
				break;
			case 120u:
			case 122u:
				initInvisibleEntityIds_.AddEntriesFrom(ref input, _repeated_initInvisibleEntityIds_codec);
				break;
			}
		}
	}
}
