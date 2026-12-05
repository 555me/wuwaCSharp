using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SeamlessTeleportArgs : IMessage<SeamlessTeleportArgs>, IMessage, IEquatable<SeamlessTeleportArgs>, IDeepCloneable<SeamlessTeleportArgs>, IBufferMessage
{
	public enum ArgsOneofCase
	{
		None,
		ClientTriggerTeleportPb,
		NoRenderPortalCtx,
		LongPressInteractTeleportPb
	}

	private UnknownFieldSet _unknownFields;

	public const int ClientTriggerTeleportPbFieldNumber = 1;

	public const int NoRenderPortalCtxFieldNumber = 2;

	public const int LongPressInteractTeleportPbFieldNumber = 3;

	private object args_;

	private ArgsOneofCase argsCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientTriggerTeleportPb ClientTriggerTeleportPb
	{
		get
		{
			if (argsCase_ != ArgsOneofCase.ClientTriggerTeleportPb)
			{
				return null;
			}
			return (ClientTriggerTeleportPb)args_;
		}
		set
		{
			args_ = value;
			argsCase_ = ((value != null) ? ArgsOneofCase.ClientTriggerTeleportPb : ArgsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NoRenderPortalCtx NoRenderPortalCtx
	{
		get
		{
			if (argsCase_ != ArgsOneofCase.NoRenderPortalCtx)
			{
				return null;
			}
			return (NoRenderPortalCtx)args_;
		}
		set
		{
			args_ = value;
			argsCase_ = ((value != null) ? ArgsOneofCase.NoRenderPortalCtx : ArgsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongPressInteractTeleportPb LongPressInteractTeleportPb
	{
		get
		{
			if (argsCase_ != ArgsOneofCase.LongPressInteractTeleportPb)
			{
				return null;
			}
			return (LongPressInteractTeleportPb)args_;
		}
		set
		{
			args_ = value;
			argsCase_ = ((value != null) ? ArgsOneofCase.LongPressInteractTeleportPb : ArgsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArgsOneofCase ArgsCase => argsCase_;

	public static SeamlessTeleportArgs Create()
	{
		return new SeamlessTeleportArgs();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportArgs()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportArgs(SeamlessTeleportArgs other)
		: this()
	{
		switch (other.ArgsCase)
		{
		case ArgsOneofCase.ClientTriggerTeleportPb:
			ClientTriggerTeleportPb = other.ClientTriggerTeleportPb.Clone();
			break;
		case ArgsOneofCase.NoRenderPortalCtx:
			NoRenderPortalCtx = other.NoRenderPortalCtx.Clone();
			break;
		case ArgsOneofCase.LongPressInteractTeleportPb:
			LongPressInteractTeleportPb = other.LongPressInteractTeleportPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportArgs Clone()
	{
		return new SeamlessTeleportArgs(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearArgs()
	{
		argsCase_ = ArgsOneofCase.None;
		args_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SeamlessTeleportArgs);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SeamlessTeleportArgs other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ClientTriggerTeleportPb, other.ClientTriggerTeleportPb))
		{
			return false;
		}
		if (!object.Equals(NoRenderPortalCtx, other.NoRenderPortalCtx))
		{
			return false;
		}
		if (!object.Equals(LongPressInteractTeleportPb, other.LongPressInteractTeleportPb))
		{
			return false;
		}
		if (ArgsCase != other.ArgsCase)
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
		if (argsCase_ == ArgsOneofCase.ClientTriggerTeleportPb)
		{
			num ^= ClientTriggerTeleportPb.GetHashCode();
		}
		if (argsCase_ == ArgsOneofCase.NoRenderPortalCtx)
		{
			num ^= NoRenderPortalCtx.GetHashCode();
		}
		if (argsCase_ == ArgsOneofCase.LongPressInteractTeleportPb)
		{
			num ^= LongPressInteractTeleportPb.GetHashCode();
		}
		num ^= (int)argsCase_;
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
		if (argsCase_ == ArgsOneofCase.ClientTriggerTeleportPb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ClientTriggerTeleportPb);
		}
		if (argsCase_ == ArgsOneofCase.NoRenderPortalCtx)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)NoRenderPortalCtx);
		}
		if (argsCase_ == ArgsOneofCase.LongPressInteractTeleportPb)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)LongPressInteractTeleportPb);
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
		if (argsCase_ == ArgsOneofCase.ClientTriggerTeleportPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientTriggerTeleportPb);
		}
		if (argsCase_ == ArgsOneofCase.NoRenderPortalCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NoRenderPortalCtx);
		}
		if (argsCase_ == ArgsOneofCase.LongPressInteractTeleportPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongPressInteractTeleportPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SeamlessTeleportArgs other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.ArgsCase)
		{
		case ArgsOneofCase.ClientTriggerTeleportPb:
			if (ClientTriggerTeleportPb == null)
			{
				ClientTriggerTeleportPb = new ClientTriggerTeleportPb();
			}
			ClientTriggerTeleportPb.MergeFrom(other.ClientTriggerTeleportPb);
			break;
		case ArgsOneofCase.NoRenderPortalCtx:
			if (NoRenderPortalCtx == null)
			{
				NoRenderPortalCtx = new NoRenderPortalCtx();
			}
			NoRenderPortalCtx.MergeFrom(other.NoRenderPortalCtx);
			break;
		case ArgsOneofCase.LongPressInteractTeleportPb:
			if (LongPressInteractTeleportPb == null)
			{
				LongPressInteractTeleportPb = new LongPressInteractTeleportPb();
			}
			LongPressInteractTeleportPb.MergeFrom(other.LongPressInteractTeleportPb);
			break;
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
			{
				ClientTriggerTeleportPb clientTriggerTeleportPb = new ClientTriggerTeleportPb();
				if (argsCase_ == ArgsOneofCase.ClientTriggerTeleportPb)
				{
					clientTriggerTeleportPb.MergeFrom(ClientTriggerTeleportPb);
				}
				input.ReadMessage((IMessage)(object)clientTriggerTeleportPb);
				ClientTriggerTeleportPb = clientTriggerTeleportPb;
				break;
			}
			case 18u:
			{
				NoRenderPortalCtx noRenderPortalCtx = new NoRenderPortalCtx();
				if (argsCase_ == ArgsOneofCase.NoRenderPortalCtx)
				{
					noRenderPortalCtx.MergeFrom(NoRenderPortalCtx);
				}
				input.ReadMessage((IMessage)(object)noRenderPortalCtx);
				NoRenderPortalCtx = noRenderPortalCtx;
				break;
			}
			case 26u:
			{
				LongPressInteractTeleportPb longPressInteractTeleportPb = new LongPressInteractTeleportPb();
				if (argsCase_ == ArgsOneofCase.LongPressInteractTeleportPb)
				{
					longPressInteractTeleportPb.MergeFrom(LongPressInteractTeleportPb);
				}
				input.ReadMessage((IMessage)(object)longPressInteractTeleportPb);
				LongPressInteractTeleportPb = longPressInteractTeleportPb;
				break;
			}
			}
		}
	}
}
