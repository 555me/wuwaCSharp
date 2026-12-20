using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemovePlacementFromBoardNotify)]
public sealed class RemovePlacementFromBoardNotify : IMessage<RemovePlacementFromBoardNotify>, IMessage, IEquatable<RemovePlacementFromBoardNotify>, IDeepCloneable<RemovePlacementFromBoardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BoardEntityConfigIdFieldNumber = 12;

	private int boardEntityConfigId_;

	public const int GridInfoFieldNumber = 2;

	private OccupiedBoardGridInfo gridInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static RemovePlacementFromBoardNotify Create()
	{
		return new RemovePlacementFromBoardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemovePlacementFromBoardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemovePlacementFromBoardNotify(RemovePlacementFromBoardNotify other)
		: this()
	{
		boardEntityConfigId_ = other.boardEntityConfigId_;
		gridInfo_ = ((other.gridInfo_ != null) ? other.gridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemovePlacementFromBoardNotify Clone()
	{
		return new RemovePlacementFromBoardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemovePlacementFromBoardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemovePlacementFromBoardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BoardEntityConfigId != other.BoardEntityConfigId)
		{
			return false;
		}
		if (!object.Equals(GridInfo, other.GridInfo))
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
		if (BoardEntityConfigId != 0)
		{
			num ^= BoardEntityConfigId.GetHashCode();
		}
		if (gridInfo_ != null)
		{
			num ^= GridInfo.GetHashCode();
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
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GridInfo);
		}
		if (BoardEntityConfigId != 0)
		{
			output.WriteRawTag((byte)96);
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
		if (BoardEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoardEntityConfigId);
		}
		if (gridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemovePlacementFromBoardNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.BoardEntityConfigId != 0)
		{
			BoardEntityConfigId = other.BoardEntityConfigId;
		}
		if (other.gridInfo_ != null)
		{
			if (gridInfo_ == null)
			{
				GridInfo = new OccupiedBoardGridInfo();
			}
			GridInfo.MergeFrom(other.GridInfo);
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
			case 18u:
				if (gridInfo_ == null)
				{
					GridInfo = new OccupiedBoardGridInfo();
				}
				input.ReadMessage((IMessage)(object)GridInfo);
				break;
			case 96u:
				BoardEntityConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
