using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsOpData : IMessage<SurvivorsOpData>, IMessage, IEquatable<SurvivorsOpData>, IDeepCloneable<SurvivorsOpData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		TokenAwardView = 1,
		TokenSelectView = 2,
		WeaponSelectView = 3,
		ShopView = 4,
		EvolveView = 6,
		ResultView = 7,
		RoleOrWeaponUpView = 8
	}

	private static readonly MessageParser<SurvivorsOpData> _parser = new MessageParser<SurvivorsOpData>((Func<SurvivorsOpData>)(() => new SurvivorsOpData()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1000;

	private int incId_;

	public const int TokenAwardViewFieldNumber = 1;

	public const int TokenSelectViewFieldNumber = 2;

	public const int WeaponSelectViewFieldNumber = 3;

	public const int ShopViewFieldNumber = 4;

	public const int EvolveViewFieldNumber = 6;

	public const int ResultViewFieldNumber = 7;

	public const int RoleOrWeaponUpViewFieldNumber = 8;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SurvivorsOpData> Parser => _parser;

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
	public TokenAwardView TokenAwardView
	{
		get
		{
			if (dataCase_ != DataOneofCase.TokenAwardView)
			{
				return null;
			}
			return (TokenAwardView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TokenAwardView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TokenSelectView TokenSelectView
	{
		get
		{
			if (dataCase_ != DataOneofCase.TokenSelectView)
			{
				return null;
			}
			return (TokenSelectView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TokenSelectView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponSelectView WeaponSelectView
	{
		get
		{
			if (dataCase_ != DataOneofCase.WeaponSelectView)
			{
				return null;
			}
			return (WeaponSelectView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.WeaponSelectView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopView ShopView
	{
		get
		{
			if (dataCase_ != DataOneofCase.ShopView)
			{
				return null;
			}
			return (ShopView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ShopView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EvolveView EvolveView
	{
		get
		{
			if (dataCase_ != DataOneofCase.EvolveView)
			{
				return null;
			}
			return (EvolveView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EvolveView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResultView ResultView
	{
		get
		{
			if (dataCase_ != DataOneofCase.ResultView)
			{
				return null;
			}
			return (ResultView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ResultView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleOrWeaponUpView RoleOrWeaponUpView
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleOrWeaponUpView)
			{
				return null;
			}
			return (RoleOrWeaponUpView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleOrWeaponUpView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static SurvivorsOpData Create()
	{
		return new SurvivorsOpData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpData(SurvivorsOpData other)
		: this()
	{
		incId_ = other.incId_;
		switch (other.DataCase)
		{
		case DataOneofCase.TokenAwardView:
			TokenAwardView = other.TokenAwardView.Clone();
			break;
		case DataOneofCase.TokenSelectView:
			TokenSelectView = other.TokenSelectView.Clone();
			break;
		case DataOneofCase.WeaponSelectView:
			WeaponSelectView = other.WeaponSelectView.Clone();
			break;
		case DataOneofCase.ShopView:
			ShopView = other.ShopView.Clone();
			break;
		case DataOneofCase.EvolveView:
			EvolveView = other.EvolveView.Clone();
			break;
		case DataOneofCase.ResultView:
			ResultView = other.ResultView.Clone();
			break;
		case DataOneofCase.RoleOrWeaponUpView:
			RoleOrWeaponUpView = other.RoleOrWeaponUpView.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpData Clone()
	{
		return new SurvivorsOpData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsOpData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsOpData other)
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
		if (!object.Equals(TokenAwardView, other.TokenAwardView))
		{
			return false;
		}
		if (!object.Equals(TokenSelectView, other.TokenSelectView))
		{
			return false;
		}
		if (!object.Equals(WeaponSelectView, other.WeaponSelectView))
		{
			return false;
		}
		if (!object.Equals(ShopView, other.ShopView))
		{
			return false;
		}
		if (!object.Equals(EvolveView, other.EvolveView))
		{
			return false;
		}
		if (!object.Equals(ResultView, other.ResultView))
		{
			return false;
		}
		if (!object.Equals(RoleOrWeaponUpView, other.RoleOrWeaponUpView))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (dataCase_ == DataOneofCase.TokenAwardView)
		{
			num ^= TokenAwardView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TokenSelectView)
		{
			num ^= TokenSelectView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.WeaponSelectView)
		{
			num ^= WeaponSelectView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ShopView)
		{
			num ^= ShopView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EvolveView)
		{
			num ^= EvolveView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ResultView)
		{
			num ^= ResultView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleOrWeaponUpView)
		{
			num ^= RoleOrWeaponUpView.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.TokenAwardView)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)TokenAwardView);
		}
		if (dataCase_ == DataOneofCase.TokenSelectView)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TokenSelectView);
		}
		if (dataCase_ == DataOneofCase.WeaponSelectView)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)WeaponSelectView);
		}
		if (dataCase_ == DataOneofCase.ShopView)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ShopView);
		}
		if (dataCase_ == DataOneofCase.EvolveView)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)EvolveView);
		}
		if (dataCase_ == DataOneofCase.ResultView)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)ResultView);
		}
		if (dataCase_ == DataOneofCase.RoleOrWeaponUpView)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)RoleOrWeaponUpView);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)192, (byte)62);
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
		if (IncId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (dataCase_ == DataOneofCase.TokenAwardView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TokenAwardView);
		}
		if (dataCase_ == DataOneofCase.TokenSelectView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TokenSelectView);
		}
		if (dataCase_ == DataOneofCase.WeaponSelectView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeaponSelectView);
		}
		if (dataCase_ == DataOneofCase.ShopView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShopView);
		}
		if (dataCase_ == DataOneofCase.EvolveView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EvolveView);
		}
		if (dataCase_ == DataOneofCase.ResultView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ResultView);
		}
		if (dataCase_ == DataOneofCase.RoleOrWeaponUpView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleOrWeaponUpView);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsOpData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.TokenAwardView:
			if (TokenAwardView == null)
			{
				TokenAwardView = new TokenAwardView();
			}
			TokenAwardView.MergeFrom(other.TokenAwardView);
			break;
		case DataOneofCase.TokenSelectView:
			if (TokenSelectView == null)
			{
				TokenSelectView = new TokenSelectView();
			}
			TokenSelectView.MergeFrom(other.TokenSelectView);
			break;
		case DataOneofCase.WeaponSelectView:
			if (WeaponSelectView == null)
			{
				WeaponSelectView = new WeaponSelectView();
			}
			WeaponSelectView.MergeFrom(other.WeaponSelectView);
			break;
		case DataOneofCase.ShopView:
			if (ShopView == null)
			{
				ShopView = new ShopView();
			}
			ShopView.MergeFrom(other.ShopView);
			break;
		case DataOneofCase.EvolveView:
			if (EvolveView == null)
			{
				EvolveView = new EvolveView();
			}
			EvolveView.MergeFrom(other.EvolveView);
			break;
		case DataOneofCase.ResultView:
			if (ResultView == null)
			{
				ResultView = new ResultView();
			}
			ResultView.MergeFrom(other.ResultView);
			break;
		case DataOneofCase.RoleOrWeaponUpView:
			if (RoleOrWeaponUpView == null)
			{
				RoleOrWeaponUpView = new RoleOrWeaponUpView();
			}
			RoleOrWeaponUpView.MergeFrom(other.RoleOrWeaponUpView);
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
				TokenAwardView tokenAwardView = new TokenAwardView();
				if (dataCase_ == DataOneofCase.TokenAwardView)
				{
					tokenAwardView.MergeFrom(TokenAwardView);
				}
				input.ReadMessage((IMessage)(object)tokenAwardView);
				TokenAwardView = tokenAwardView;
				break;
			}
			case 18u:
			{
				TokenSelectView tokenSelectView = new TokenSelectView();
				if (dataCase_ == DataOneofCase.TokenSelectView)
				{
					tokenSelectView.MergeFrom(TokenSelectView);
				}
				input.ReadMessage((IMessage)(object)tokenSelectView);
				TokenSelectView = tokenSelectView;
				break;
			}
			case 26u:
			{
				WeaponSelectView weaponSelectView = new WeaponSelectView();
				if (dataCase_ == DataOneofCase.WeaponSelectView)
				{
					weaponSelectView.MergeFrom(WeaponSelectView);
				}
				input.ReadMessage((IMessage)(object)weaponSelectView);
				WeaponSelectView = weaponSelectView;
				break;
			}
			case 34u:
			{
				ShopView shopView = new ShopView();
				if (dataCase_ == DataOneofCase.ShopView)
				{
					shopView.MergeFrom(ShopView);
				}
				input.ReadMessage((IMessage)(object)shopView);
				ShopView = shopView;
				break;
			}
			case 50u:
			{
				EvolveView evolveView = new EvolveView();
				if (dataCase_ == DataOneofCase.EvolveView)
				{
					evolveView.MergeFrom(EvolveView);
				}
				input.ReadMessage((IMessage)(object)evolveView);
				EvolveView = evolveView;
				break;
			}
			case 58u:
			{
				ResultView resultView = new ResultView();
				if (dataCase_ == DataOneofCase.ResultView)
				{
					resultView.MergeFrom(ResultView);
				}
				input.ReadMessage((IMessage)(object)resultView);
				ResultView = resultView;
				break;
			}
			case 66u:
			{
				RoleOrWeaponUpView roleOrWeaponUpView = new RoleOrWeaponUpView();
				if (dataCase_ == DataOneofCase.RoleOrWeaponUpView)
				{
					roleOrWeaponUpView.MergeFrom(RoleOrWeaponUpView);
				}
				input.ReadMessage((IMessage)(object)roleOrWeaponUpView);
				RoleOrWeaponUpView = roleOrWeaponUpView;
				break;
			}
			case 8000u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
