using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowStartNotify)]
public sealed class FlowStartNotify : IMessage<FlowStartNotify>, IMessage, IEquatable<FlowStartNotify>, IDeepCloneable<FlowStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIncIdFieldNumber = 11;

	private long flowIncId_;

	public const int FlowListNameFieldNumber = 7;

	private string flowListName_ = "";

	public const int FlowIdFieldNumber = 14;

	private int flowId_;

	public const int StateIdFieldNumber = 5;

	private int stateId_;

	public const int GameCtxFieldNumber = 10;

	private GameCtxPb gameCtx_;

	public const int PlotModeFieldNumber = 15;

	private string plotMode_ = "";

	public const int AsyncFieldNumber = 8;

	private bool async_;

	public const int IsSkipFieldNumber = 6;

	private bool isSkip_;

	public const int HasPlotPosFieldNumber = 1;

	private bool hasPlotPos_;

	public const int PlotPosFieldNumber = 13;

	private Vector plotPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowIncId
	{
		get
		{
			return flowIncId_;
		}
		set
		{
			flowIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FlowListName
	{
		get
		{
			return flowListName_;
		}
		set
		{
			flowListName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FlowId
	{
		get
		{
			return flowId_;
		}
		set
		{
			flowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StateId
	{
		get
		{
			return stateId_;
		}
		set
		{
			stateId_ = value;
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
	public string PlotMode
	{
		get
		{
			return plotMode_;
		}
		set
		{
			plotMode_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Async
	{
		get
		{
			return async_;
		}
		set
		{
			async_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSkip
	{
		get
		{
			return isSkip_;
		}
		set
		{
			isSkip_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlotPos
	{
		get
		{
			return hasPlotPos_;
		}
		set
		{
			hasPlotPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector PlotPos
	{
		get
		{
			return plotPos_;
		}
		set
		{
			plotPos_ = value;
		}
	}

	public static FlowStartNotify Create()
	{
		return new FlowStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowStartNotify(FlowStartNotify other)
		: this()
	{
		flowIncId_ = other.flowIncId_;
		flowListName_ = other.flowListName_;
		flowId_ = other.flowId_;
		stateId_ = other.stateId_;
		gameCtx_ = ((other.gameCtx_ != null) ? other.gameCtx_.Clone() : null);
		plotMode_ = other.plotMode_;
		async_ = other.async_;
		isSkip_ = other.isSkip_;
		hasPlotPos_ = other.hasPlotPos_;
		plotPos_ = ((other.plotPos_ != null) ? other.plotPos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowStartNotify Clone()
	{
		return new FlowStartNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowStartNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowIncId != other.FlowIncId)
		{
			return false;
		}
		if (FlowListName != other.FlowListName)
		{
			return false;
		}
		if (FlowId != other.FlowId)
		{
			return false;
		}
		if (StateId != other.StateId)
		{
			return false;
		}
		if (!object.Equals(GameCtx, other.GameCtx))
		{
			return false;
		}
		if (PlotMode != other.PlotMode)
		{
			return false;
		}
		if (Async != other.Async)
		{
			return false;
		}
		if (IsSkip != other.IsSkip)
		{
			return false;
		}
		if (HasPlotPos != other.HasPlotPos)
		{
			return false;
		}
		if (!object.Equals(PlotPos, other.PlotPos))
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
		if (FlowIncId != 0L)
		{
			num ^= FlowIncId.GetHashCode();
		}
		if (FlowListName.Length != 0)
		{
			num ^= FlowListName.GetHashCode();
		}
		if (FlowId != 0)
		{
			num ^= FlowId.GetHashCode();
		}
		if (StateId != 0)
		{
			num ^= StateId.GetHashCode();
		}
		if (gameCtx_ != null)
		{
			num ^= GameCtx.GetHashCode();
		}
		if (PlotMode.Length != 0)
		{
			num ^= PlotMode.GetHashCode();
		}
		if (Async)
		{
			num ^= Async.GetHashCode();
		}
		if (IsSkip)
		{
			num ^= IsSkip.GetHashCode();
		}
		if (HasPlotPos)
		{
			num ^= HasPlotPos.GetHashCode();
		}
		if (plotPos_ != null)
		{
			num ^= PlotPos.GetHashCode();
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
		if (HasPlotPos)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(HasPlotPos);
		}
		if (StateId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(StateId);
		}
		if (IsSkip)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsSkip);
		}
		if (FlowListName.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(FlowListName);
		}
		if (Async)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(Async);
		}
		if (gameCtx_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)GameCtx);
		}
		if (FlowIncId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(FlowIncId);
		}
		if (plotPos_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PlotPos);
		}
		if (FlowId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(FlowId);
		}
		if (PlotMode.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(PlotMode);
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
		if (FlowIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowIncId);
		}
		if (FlowListName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FlowListName);
		}
		if (FlowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlowId);
		}
		if (StateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateId);
		}
		if (gameCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameCtx);
		}
		if (PlotMode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlotMode);
		}
		if (Async)
		{
			num += 2;
		}
		if (IsSkip)
		{
			num += 2;
		}
		if (HasPlotPos)
		{
			num += 2;
		}
		if (plotPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlotPos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowStartNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.FlowIncId != 0L)
		{
			FlowIncId = other.FlowIncId;
		}
		if (other.FlowListName.Length != 0)
		{
			FlowListName = other.FlowListName;
		}
		if (other.FlowId != 0)
		{
			FlowId = other.FlowId;
		}
		if (other.StateId != 0)
		{
			StateId = other.StateId;
		}
		if (other.gameCtx_ != null)
		{
			if (gameCtx_ == null)
			{
				GameCtx = new GameCtxPb();
			}
			GameCtx.MergeFrom(other.GameCtx);
		}
		if (other.PlotMode.Length != 0)
		{
			PlotMode = other.PlotMode;
		}
		if (other.Async)
		{
			Async = other.Async;
		}
		if (other.IsSkip)
		{
			IsSkip = other.IsSkip;
		}
		if (other.HasPlotPos)
		{
			HasPlotPos = other.HasPlotPos;
		}
		if (other.plotPos_ != null)
		{
			if (plotPos_ == null)
			{
				PlotPos = new Vector();
			}
			PlotPos.MergeFrom(other.PlotPos);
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
			case 8u:
				HasPlotPos = input.ReadBool();
				break;
			case 40u:
				StateId = input.ReadInt32();
				break;
			case 48u:
				IsSkip = input.ReadBool();
				break;
			case 58u:
				FlowListName = input.ReadString();
				break;
			case 64u:
				Async = input.ReadBool();
				break;
			case 82u:
				if (gameCtx_ == null)
				{
					GameCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)GameCtx);
				break;
			case 88u:
				FlowIncId = input.ReadInt64();
				break;
			case 106u:
				if (plotPos_ == null)
				{
					PlotPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)PlotPos);
				break;
			case 112u:
				FlowId = input.ReadInt32();
				break;
			case 122u:
				PlotMode = input.ReadString();
				break;
			}
		}
	}
}
