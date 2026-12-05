using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AddPlacementNotify)]
public sealed class AddPlacementNotify : IMessage<AddPlacementNotify>, IMessage, IEquatable<AddPlacementNotify>, IDeepCloneable<AddPlacementNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GridInfoFieldNumber = 6;

	private OccupiedBoardGridInfo gridInfo_;

	public const int BoardEntityConfigIdFieldNumber = 9;

	private int boardEntityConfigId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OccupiedBoardGridInfo GridInfo
	{
		get
		{
			return gridInfo_;
		}
		set
		{
			gridInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoardEntityConfigId
	{
		get
		{
			return boardEntityConfigId_;
		}
		set
		{
			boardEntityConfigId_ = value;
		}
	}

	public static AddPlacementNotify Create()
	{
		return new AddPlacementNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddPlacementNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddPlacementNotify(AddPlacementNotify other)
		: this()
	{
		gridInfo_ = ((other.gridInfo_ != null) ? other.gridInfo_.Clone() : null);
		boardEntityConfigId_ = other.boardEntityConfigId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddPlacementNotify Clone()
	{
		return new AddPlacementNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddPlacementNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddPlacementNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GridInfo, other.GridInfo))
		{
			return false;
		}
		if (BoardEntityConfigId != other.BoardEntityConfigId)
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
		if (gridInfo_ != null)
		{
			num ^= GridInfo.GetHashCode();
		}
		if (BoardEntityConfigId != 0)
		{
			num ^= BoardEntityConfigId.GetHashCode();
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
		if (gridInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)GridInfo);
		}
		if (BoardEntityConfigId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(BoardEntityConfigId);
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
		if (gridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridInfo);
		}
		if (BoardEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoardEntityConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddPlacementNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gridInfo_ != null)
		{
			if (gridInfo_ == null)
			{
				GridInfo = new OccupiedBoardGridInfo();
			}
			GridInfo.MergeFrom(other.GridInfo);
		}
		if (other.BoardEntityConfigId != 0)
		{
			BoardEntityConfigId = other.BoardEntityConfigId;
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
			case 50u:
				if (gridInfo_ == null)
				{
					GridInfo = new OccupiedBoardGridInfo();
				}
				input.ReadMessage((IMessage)(object)GridInfo);
				break;
			case 72u:
				BoardEntityConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
