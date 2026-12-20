using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActionNotify)]
public sealed class ActionNotify : IMessage<ActionNotify>, IMessage, IEquatable<ActionNotify>, IDeepCloneable<ActionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 7;

	private int playerId_;

	public const int IncIdFieldNumber = 13;

	private int incId_;

	public const int GameCtxFieldNumber = 8;

	private GameCtxPb gameCtx_;

	public const int TotalCountFieldNumber = 2;

	private int totalCount_;

	public const int StartIndexFieldNumber = 9;

	private int startIndex_;

	public const int EndIndexFieldNumber = 12;

	private int endIndex_;

	public const int NeedFinishReqFieldNumber = 10;

	private bool needFinishReq_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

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
	public GameCtxPb GameCtx
	{
		get
		{
			return gameCtx_;
		}
		set
		{
			gameCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndIndex
	{
		get
		{
			return endIndex_;
		}
		set
		{
			endIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedFinishReq
	{
		get
		{
			return needFinishReq_;
		}
		set
		{
			needFinishReq_ = value;
		}
	}

	public static ActionNotify Create()
	{
		return new ActionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionNotify(ActionNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		incId_ = other.incId_;
		gameCtx_ = ((other.gameCtx_ != null) ? other.gameCtx_.Clone() : null);
		totalCount_ = other.totalCount_;
		startIndex_ = other.startIndex_;
		endIndex_ = other.endIndex_;
		needFinishReq_ = other.needFinishReq_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionNotify Clone()
	{
		return new ActionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!object.Equals(GameCtx, other.GameCtx))
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (EndIndex != other.EndIndex)
		{
			return false;
		}
		if (NeedFinishReq != other.NeedFinishReq)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (gameCtx_ != null)
		{
			num ^= GameCtx.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (EndIndex != 0)
		{
			num ^= EndIndex.GetHashCode();
		}
		if (NeedFinishReq)
		{
			num ^= NeedFinishReq.GetHashCode();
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
		if (TotalCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalCount);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PlayerId);
		}
		if (gameCtx_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)GameCtx);
		}
		if (StartIndex != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(StartIndex);
		}
		if (NeedFinishReq)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(NeedFinishReq);
		}
		if (EndIndex != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(EndIndex);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(IncId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (gameCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameCtx);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (EndIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndIndex);
		}
		if (NeedFinishReq)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActionNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.gameCtx_ != null)
		{
			if (gameCtx_ == null)
			{
				GameCtx = new GameCtxPb();
			}
			GameCtx.MergeFrom(other.GameCtx);
		}
		if (other.TotalCount != 0)
		{
			TotalCount = other.TotalCount;
		}
		if (other.StartIndex != 0)
		{
			StartIndex = other.StartIndex;
		}
		if (other.EndIndex != 0)
		{
			EndIndex = other.EndIndex;
		}
		if (other.NeedFinishReq)
		{
			NeedFinishReq = other.NeedFinishReq;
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
			case 16u:
				TotalCount = input.ReadInt32();
				break;
			case 56u:
				PlayerId = input.ReadInt32();
				break;
			case 66u:
				if (gameCtx_ == null)
				{
					GameCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)GameCtx);
				break;
			case 72u:
				StartIndex = input.ReadInt32();
				break;
			case 80u:
				NeedFinishReq = input.ReadBool();
				break;
			case 96u:
				EndIndex = input.ReadInt32();
				break;
			case 104u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
