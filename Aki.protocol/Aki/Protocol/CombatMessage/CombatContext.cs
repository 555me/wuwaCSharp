using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatContext : IMessage<CombatContext>, IMessage, IEquatable<CombatContext>, IDeepCloneable<CombatContext>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None,
		FsmStateChangeContext,
		SkillContext,
		MontageContext,
		AddBuffContext,
		BulletContext
	}

	private UnknownFieldSet _unknownFields;

	public const int FsmStateChangeContextFieldNumber = 1;

	public const int SkillContextFieldNumber = 2;

	public const int MontageContextFieldNumber = 3;

	public const int AddBuffContextFieldNumber = 4;

	public const int BulletContextFieldNumber = 5;

	private object message_;

	private MessageOneofCase messageCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateChangeContext FsmStateChangeContext
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmStateChangeContext)
			{
				return null;
			}
			return (FsmStateChangeContext)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmStateChangeContext : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillContext SkillContext
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SkillContext)
			{
				return null;
			}
			return (SkillContext)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SkillContext : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontageContext MontageContext
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MontageContext)
			{
				return null;
			}
			return (MontageContext)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MontageContext : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddBuffContext AddBuffContext
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AddBuffContext)
			{
				return null;
			}
			return (AddBuffContext)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AddBuffContext : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletContext BulletContext
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BulletContext)
			{
				return null;
			}
			return (BulletContext)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BulletContext : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatContext Create()
	{
		return new CombatContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatContext(CombatContext other)
		: this()
	{
		switch (other.MessageCase)
		{
		case MessageOneofCase.FsmStateChangeContext:
			FsmStateChangeContext = other.FsmStateChangeContext.Clone();
			break;
		case MessageOneofCase.SkillContext:
			SkillContext = other.SkillContext.Clone();
			break;
		case MessageOneofCase.MontageContext:
			MontageContext = other.MontageContext.Clone();
			break;
		case MessageOneofCase.AddBuffContext:
			AddBuffContext = other.AddBuffContext.Clone();
			break;
		case MessageOneofCase.BulletContext:
			BulletContext = other.BulletContext.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatContext Clone()
	{
		return new CombatContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessage()
	{
		messageCase_ = MessageOneofCase.None;
		message_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FsmStateChangeContext, other.FsmStateChangeContext))
		{
			return false;
		}
		if (!object.Equals(SkillContext, other.SkillContext))
		{
			return false;
		}
		if (!object.Equals(MontageContext, other.MontageContext))
		{
			return false;
		}
		if (!object.Equals(AddBuffContext, other.AddBuffContext))
		{
			return false;
		}
		if (!object.Equals(BulletContext, other.BulletContext))
		{
			return false;
		}
		if (MessageCase != other.MessageCase)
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
		if (messageCase_ == MessageOneofCase.FsmStateChangeContext)
		{
			num ^= FsmStateChangeContext.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SkillContext)
		{
			num ^= SkillContext.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MontageContext)
		{
			num ^= MontageContext.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AddBuffContext)
		{
			num ^= AddBuffContext.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BulletContext)
		{
			num ^= BulletContext.GetHashCode();
		}
		num ^= (int)messageCase_;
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
		if (messageCase_ == MessageOneofCase.FsmStateChangeContext)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FsmStateChangeContext);
		}
		if (messageCase_ == MessageOneofCase.SkillContext)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SkillContext);
		}
		if (messageCase_ == MessageOneofCase.MontageContext)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MontageContext);
		}
		if (messageCase_ == MessageOneofCase.AddBuffContext)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)AddBuffContext);
		}
		if (messageCase_ == MessageOneofCase.BulletContext)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)BulletContext);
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
		if (messageCase_ == MessageOneofCase.FsmStateChangeContext)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmStateChangeContext);
		}
		if (messageCase_ == MessageOneofCase.SkillContext)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillContext);
		}
		if (messageCase_ == MessageOneofCase.MontageContext)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MontageContext);
		}
		if (messageCase_ == MessageOneofCase.AddBuffContext)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AddBuffContext);
		}
		if (messageCase_ == MessageOneofCase.BulletContext)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BulletContext);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatContext other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.MessageCase)
		{
		case MessageOneofCase.FsmStateChangeContext:
			if (FsmStateChangeContext == null)
			{
				FsmStateChangeContext = new FsmStateChangeContext();
			}
			FsmStateChangeContext.MergeFrom(other.FsmStateChangeContext);
			break;
		case MessageOneofCase.SkillContext:
			if (SkillContext == null)
			{
				SkillContext = new SkillContext();
			}
			SkillContext.MergeFrom(other.SkillContext);
			break;
		case MessageOneofCase.MontageContext:
			if (MontageContext == null)
			{
				MontageContext = new MontageContext();
			}
			MontageContext.MergeFrom(other.MontageContext);
			break;
		case MessageOneofCase.AddBuffContext:
			if (AddBuffContext == null)
			{
				AddBuffContext = new AddBuffContext();
			}
			AddBuffContext.MergeFrom(other.AddBuffContext);
			break;
		case MessageOneofCase.BulletContext:
			if (BulletContext == null)
			{
				BulletContext = new BulletContext();
			}
			BulletContext.MergeFrom(other.BulletContext);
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
				FsmStateChangeContext fsmStateChangeContext = new FsmStateChangeContext();
				if (messageCase_ == MessageOneofCase.FsmStateChangeContext)
				{
					fsmStateChangeContext.MergeFrom(FsmStateChangeContext);
				}
				input.ReadMessage((IMessage)(object)fsmStateChangeContext);
				FsmStateChangeContext = fsmStateChangeContext;
				break;
			}
			case 18u:
			{
				SkillContext skillContext = new SkillContext();
				if (messageCase_ == MessageOneofCase.SkillContext)
				{
					skillContext.MergeFrom(SkillContext);
				}
				input.ReadMessage((IMessage)(object)skillContext);
				SkillContext = skillContext;
				break;
			}
			case 26u:
			{
				MontageContext montageContext = new MontageContext();
				if (messageCase_ == MessageOneofCase.MontageContext)
				{
					montageContext.MergeFrom(MontageContext);
				}
				input.ReadMessage((IMessage)(object)montageContext);
				MontageContext = montageContext;
				break;
			}
			case 34u:
			{
				AddBuffContext addBuffContext = new AddBuffContext();
				if (messageCase_ == MessageOneofCase.AddBuffContext)
				{
					addBuffContext.MergeFrom(AddBuffContext);
				}
				input.ReadMessage((IMessage)(object)addBuffContext);
				AddBuffContext = addBuffContext;
				break;
			}
			case 42u:
			{
				BulletContext bulletContext = new BulletContext();
				if (messageCase_ == MessageOneofCase.BulletContext)
				{
					bulletContext.MergeFrom(BulletContext);
				}
				input.ReadMessage((IMessage)(object)bulletContext);
				BulletContext = bulletContext;
				break;
			}
			}
		}
	}
}
