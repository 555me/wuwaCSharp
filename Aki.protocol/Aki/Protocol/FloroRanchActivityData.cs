using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchActivityData : IMessage<FloroRanchActivityData>, IMessage, IEquatable<FloroRanchActivityData>, IDeepCloneable<FloroRanchActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerInfoFieldNumber = 1;

	private FloroRanchPlayerInfo playerInfo_;

	public const int UnSettleSubInsIdFieldNumber = 2;

	private int unSettleSubInsId_;

	public const int StageFieldNumber = 3;

	private int stage_;

	public const int CurWeeklyInsIdFieldNumber = 4;

	private int curWeeklyInsId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayerInfo PlayerInfo
	{
		get
		{
			return playerInfo_;
		}
		set
		{
			playerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnSettleSubInsId
	{
		get
		{
			return unSettleSubInsId_;
		}
		set
		{
			unSettleSubInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Stage
	{
		get
		{
			return stage_;
		}
		set
		{
			stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurWeeklyInsId
	{
		get
		{
			return curWeeklyInsId_;
		}
		set
		{
			curWeeklyInsId_ = value;
		}
	}

	public static FloroRanchActivityData Create()
	{
		return new FloroRanchActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchActivityData(FloroRanchActivityData other)
		: this()
	{
		playerInfo_ = ((other.playerInfo_ != null) ? other.playerInfo_.Clone() : null);
		unSettleSubInsId_ = other.unSettleSubInsId_;
		stage_ = other.stage_;
		curWeeklyInsId_ = other.curWeeklyInsId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchActivityData Clone()
	{
		return new FloroRanchActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PlayerInfo, other.PlayerInfo))
		{
			return false;
		}
		if (UnSettleSubInsId != other.UnSettleSubInsId)
		{
			return false;
		}
		if (Stage != other.Stage)
		{
			return false;
		}
		if (CurWeeklyInsId != other.CurWeeklyInsId)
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
		if (playerInfo_ != null)
		{
			num ^= PlayerInfo.GetHashCode();
		}
		if (UnSettleSubInsId != 0)
		{
			num ^= UnSettleSubInsId.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (CurWeeklyInsId != 0)
		{
			num ^= CurWeeklyInsId.GetHashCode();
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
		if (playerInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PlayerInfo);
		}
		if (UnSettleSubInsId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(UnSettleSubInsId);
		}
		if (Stage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Stage);
		}
		if (CurWeeklyInsId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurWeeklyInsId);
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
		if (playerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerInfo);
		}
		if (UnSettleSubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnSettleSubInsId);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (CurWeeklyInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWeeklyInsId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.playerInfo_ != null)
		{
			if (playerInfo_ == null)
			{
				PlayerInfo = new FloroRanchPlayerInfo();
			}
			PlayerInfo.MergeFrom(other.PlayerInfo);
		}
		if (other.UnSettleSubInsId != 0)
		{
			UnSettleSubInsId = other.UnSettleSubInsId;
		}
		if (other.Stage != 0)
		{
			Stage = other.Stage;
		}
		if (other.CurWeeklyInsId != 0)
		{
			CurWeeklyInsId = other.CurWeeklyInsId;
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
				if (playerInfo_ == null)
				{
					PlayerInfo = new FloroRanchPlayerInfo();
				}
				input.ReadMessage((IMessage)(object)PlayerInfo);
				break;
			case 16u:
				UnSettleSubInsId = input.ReadInt32();
				break;
			case 24u:
				Stage = input.ReadInt32();
				break;
			case 32u:
				CurWeeklyInsId = input.ReadInt32();
				break;
			}
		}
	}
}
