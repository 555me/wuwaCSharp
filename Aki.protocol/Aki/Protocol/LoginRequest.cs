using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LoginRequest)]
public sealed class LoginRequest : IMessage<LoginRequest>, IMessage, IEquatable<LoginRequest>, IDeepCloneable<LoginRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int AccountFieldNumber = 2;

	private string account_ = "";

	public const int LoginTraceIdFieldNumber = 3;

	private string loginTraceId_ = "";

	public const int TokenFieldNumber = 4;

	private string token_ = "";

	public const int AppVersionFieldNumber = 5;

	private string appVersion_ = "";

	public const int LauncherVersionFieldNumber = 6;

	private string launcherVersion_ = "";

	public const int ResourceVersionFieldNumber = 7;

	private string resourceVersion_ = "";

	public const int ClientBasicInfoFieldNumber = 8;

	private ClientBasicInfo clientBasicInfo_;

	public const int DevLoginCheckDataFieldNumber = 9;

	private DevLoginCheckData devLoginCheckData_;

	public const int PublicResourceVersionInfoFieldNumber = 10;

	private PublicResourceVersionInfo publicResourceVersionInfo_;

	public const int AceBlackProductAccountInfoFieldNumber = 11;

	private AceBlackProductAccountInfo aceBlackProductAccountInfo_;

	public const int PushIsOpenFieldNumber = 12;

	private bool pushIsOpen_;

	public const int GeTuiDeviceIdFieldNumber = 13;

	private string geTuiDeviceId_ = "";

	public const int PsnUserIdFieldNumber = 14;

	private string psnUserId_ = "";

	public const int PsnOnlineIdFieldNumber = 15;

	private string psnOnlineId_ = "";

	public const int PsnAccountIdFieldNumber = 16;

	private string psnAccountId_ = "";

	public const int FightDataDigestFieldNumber = 17;

	private string fightDataDigest_ = "";

	public const int PsnSocialStateFieldNumber = 18;

	private int psnSocialState_;

	public const int FsmVersionFieldNumber = 19;

	private int fsmVersion_;

	public const int ConfirmQuestResourceFieldNumber = 20;

	private bool confirmQuestResource_;

	public const int QuestResourceStateFieldNumber = 21;

	private int questResourceState_;

	public const int IsLowMemoryPlatformFieldNumber = 22;

	private bool isLowMemoryPlatform_;

	public const int SwitchStateFieldNumber = 23;

	private ESceneBlockSwithState switchState_;

	public const int DownloadResourceQuestIdFieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_downloadResourceQuestId_codec = FieldCodec.ForInt32(194u);

	private readonly RepeatedField<int> downloadResourceQuestId_ = new RepeatedField<int>();

	public const int XboxUserIdFieldNumber = 25;

	private string xboxUserId_ = "";

	public const int XboxOnlineIdFieldNumber = 26;

	private string xboxOnlineId_ = "";

	public const int XboxAccountIdFieldNumber = 27;

	private string xboxAccountId_ = "";

	public const int XboxSocialStateFieldNumber = 28;

	private int xboxSocialState_;

	public const int XstsTokenFieldNumber = 30;

	private string xstsToken_ = "";

	public const int GradedResourceVersionFieldNumber = 31;

	private string gradedResourceVersion_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Account
	{
		get
		{
			return account_;
		}
		set
		{
			account_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LoginTraceId
	{
		get
		{
			return loginTraceId_;
		}
		set
		{
			loginTraceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Token
	{
		get
		{
			return token_;
		}
		set
		{
			token_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AppVersion
	{
		get
		{
			return appVersion_;
		}
		set
		{
			appVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LauncherVersion
	{
		get
		{
			return launcherVersion_;
		}
		set
		{
			launcherVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ResourceVersion
	{
		get
		{
			return resourceVersion_;
		}
		set
		{
			resourceVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientBasicInfo ClientBasicInfo
	{
		get
		{
			return clientBasicInfo_;
		}
		set
		{
			clientBasicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DevLoginCheckData DevLoginCheckData
	{
		get
		{
			return devLoginCheckData_;
		}
		set
		{
			devLoginCheckData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicResourceVersionInfo PublicResourceVersionInfo
	{
		get
		{
			return publicResourceVersionInfo_;
		}
		set
		{
			publicResourceVersionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AceBlackProductAccountInfo AceBlackProductAccountInfo
	{
		get
		{
			return aceBlackProductAccountInfo_;
		}
		set
		{
			aceBlackProductAccountInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PushIsOpen
	{
		get
		{
			return pushIsOpen_;
		}
		set
		{
			pushIsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GeTuiDeviceId
	{
		get
		{
			return geTuiDeviceId_;
		}
		set
		{
			geTuiDeviceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnUserId
	{
		get
		{
			return psnUserId_;
		}
		set
		{
			psnUserId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnOnlineId
	{
		get
		{
			return psnOnlineId_;
		}
		set
		{
			psnOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnAccountId
	{
		get
		{
			return psnAccountId_;
		}
		set
		{
			psnAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FightDataDigest
	{
		get
		{
			return fightDataDigest_;
		}
		set
		{
			fightDataDigest_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PsnSocialState
	{
		get
		{
			return psnSocialState_;
		}
		set
		{
			psnSocialState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FsmVersion
	{
		get
		{
			return fsmVersion_;
		}
		set
		{
			fsmVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ConfirmQuestResource
	{
		get
		{
			return confirmQuestResource_;
		}
		set
		{
			confirmQuestResource_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestResourceState
	{
		get
		{
			return questResourceState_;
		}
		set
		{
			questResourceState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLowMemoryPlatform
	{
		get
		{
			return isLowMemoryPlatform_;
		}
		set
		{
			isLowMemoryPlatform_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ESceneBlockSwithState SwitchState
	{
		get
		{
			return switchState_;
		}
		set
		{
			switchState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DownloadResourceQuestId => downloadResourceQuestId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxUserId
	{
		get
		{
			return xboxUserId_;
		}
		set
		{
			xboxUserId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxOnlineId
	{
		get
		{
			return xboxOnlineId_;
		}
		set
		{
			xboxOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxAccountId
	{
		get
		{
			return xboxAccountId_;
		}
		set
		{
			xboxAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int XboxSocialState
	{
		get
		{
			return xboxSocialState_;
		}
		set
		{
			xboxSocialState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XstsToken
	{
		get
		{
			return xstsToken_;
		}
		set
		{
			xstsToken_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GradedResourceVersion
	{
		get
		{
			return gradedResourceVersion_;
		}
		set
		{
			gradedResourceVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static LoginRequest Create()
	{
		return new LoginRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoginRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoginRequest(LoginRequest other)
		: this()
	{
		id_ = other.id_;
		account_ = other.account_;
		loginTraceId_ = other.loginTraceId_;
		token_ = other.token_;
		appVersion_ = other.appVersion_;
		launcherVersion_ = other.launcherVersion_;
		resourceVersion_ = other.resourceVersion_;
		clientBasicInfo_ = ((other.clientBasicInfo_ != null) ? other.clientBasicInfo_.Clone() : null);
		devLoginCheckData_ = ((other.devLoginCheckData_ != null) ? other.devLoginCheckData_.Clone() : null);
		publicResourceVersionInfo_ = ((other.publicResourceVersionInfo_ != null) ? other.publicResourceVersionInfo_.Clone() : null);
		aceBlackProductAccountInfo_ = ((other.aceBlackProductAccountInfo_ != null) ? other.aceBlackProductAccountInfo_.Clone() : null);
		pushIsOpen_ = other.pushIsOpen_;
		geTuiDeviceId_ = other.geTuiDeviceId_;
		psnUserId_ = other.psnUserId_;
		psnOnlineId_ = other.psnOnlineId_;
		psnAccountId_ = other.psnAccountId_;
		fightDataDigest_ = other.fightDataDigest_;
		psnSocialState_ = other.psnSocialState_;
		fsmVersion_ = other.fsmVersion_;
		confirmQuestResource_ = other.confirmQuestResource_;
		questResourceState_ = other.questResourceState_;
		isLowMemoryPlatform_ = other.isLowMemoryPlatform_;
		switchState_ = other.switchState_;
		downloadResourceQuestId_ = other.downloadResourceQuestId_.Clone();
		xboxUserId_ = other.xboxUserId_;
		xboxOnlineId_ = other.xboxOnlineId_;
		xboxAccountId_ = other.xboxAccountId_;
		xboxSocialState_ = other.xboxSocialState_;
		xstsToken_ = other.xstsToken_;
		gradedResourceVersion_ = other.gradedResourceVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoginRequest Clone()
	{
		return new LoginRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoginRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoginRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Account != other.Account)
		{
			return false;
		}
		if (LoginTraceId != other.LoginTraceId)
		{
			return false;
		}
		if (Token != other.Token)
		{
			return false;
		}
		if (AppVersion != other.AppVersion)
		{
			return false;
		}
		if (LauncherVersion != other.LauncherVersion)
		{
			return false;
		}
		if (ResourceVersion != other.ResourceVersion)
		{
			return false;
		}
		if (!object.Equals(ClientBasicInfo, other.ClientBasicInfo))
		{
			return false;
		}
		if (!object.Equals(DevLoginCheckData, other.DevLoginCheckData))
		{
			return false;
		}
		if (!object.Equals(PublicResourceVersionInfo, other.PublicResourceVersionInfo))
		{
			return false;
		}
		if (!object.Equals(AceBlackProductAccountInfo, other.AceBlackProductAccountInfo))
		{
			return false;
		}
		if (PushIsOpen != other.PushIsOpen)
		{
			return false;
		}
		if (GeTuiDeviceId != other.GeTuiDeviceId)
		{
			return false;
		}
		if (PsnUserId != other.PsnUserId)
		{
			return false;
		}
		if (PsnOnlineId != other.PsnOnlineId)
		{
			return false;
		}
		if (PsnAccountId != other.PsnAccountId)
		{
			return false;
		}
		if (FightDataDigest != other.FightDataDigest)
		{
			return false;
		}
		if (PsnSocialState != other.PsnSocialState)
		{
			return false;
		}
		if (FsmVersion != other.FsmVersion)
		{
			return false;
		}
		if (ConfirmQuestResource != other.ConfirmQuestResource)
		{
			return false;
		}
		if (QuestResourceState != other.QuestResourceState)
		{
			return false;
		}
		if (IsLowMemoryPlatform != other.IsLowMemoryPlatform)
		{
			return false;
		}
		if (SwitchState != other.SwitchState)
		{
			return false;
		}
		if (!downloadResourceQuestId_.Equals(other.downloadResourceQuestId_))
		{
			return false;
		}
		if (XboxUserId != other.XboxUserId)
		{
			return false;
		}
		if (XboxOnlineId != other.XboxOnlineId)
		{
			return false;
		}
		if (XboxAccountId != other.XboxAccountId)
		{
			return false;
		}
		if (XboxSocialState != other.XboxSocialState)
		{
			return false;
		}
		if (XstsToken != other.XstsToken)
		{
			return false;
		}
		if (GradedResourceVersion != other.GradedResourceVersion)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Account.Length != 0)
		{
			num ^= Account.GetHashCode();
		}
		if (LoginTraceId.Length != 0)
		{
			num ^= LoginTraceId.GetHashCode();
		}
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
		}
		if (AppVersion.Length != 0)
		{
			num ^= AppVersion.GetHashCode();
		}
		if (LauncherVersion.Length != 0)
		{
			num ^= LauncherVersion.GetHashCode();
		}
		if (ResourceVersion.Length != 0)
		{
			num ^= ResourceVersion.GetHashCode();
		}
		if (clientBasicInfo_ != null)
		{
			num ^= ClientBasicInfo.GetHashCode();
		}
		if (devLoginCheckData_ != null)
		{
			num ^= DevLoginCheckData.GetHashCode();
		}
		if (publicResourceVersionInfo_ != null)
		{
			num ^= PublicResourceVersionInfo.GetHashCode();
		}
		if (aceBlackProductAccountInfo_ != null)
		{
			num ^= AceBlackProductAccountInfo.GetHashCode();
		}
		if (PushIsOpen)
		{
			num ^= PushIsOpen.GetHashCode();
		}
		if (GeTuiDeviceId.Length != 0)
		{
			num ^= GeTuiDeviceId.GetHashCode();
		}
		if (PsnUserId.Length != 0)
		{
			num ^= PsnUserId.GetHashCode();
		}
		if (PsnOnlineId.Length != 0)
		{
			num ^= PsnOnlineId.GetHashCode();
		}
		if (PsnAccountId.Length != 0)
		{
			num ^= PsnAccountId.GetHashCode();
		}
		if (FightDataDigest.Length != 0)
		{
			num ^= FightDataDigest.GetHashCode();
		}
		if (PsnSocialState != 0)
		{
			num ^= PsnSocialState.GetHashCode();
		}
		if (FsmVersion != 0)
		{
			num ^= FsmVersion.GetHashCode();
		}
		if (ConfirmQuestResource)
		{
			num ^= ConfirmQuestResource.GetHashCode();
		}
		if (QuestResourceState != 0)
		{
			num ^= QuestResourceState.GetHashCode();
		}
		if (IsLowMemoryPlatform)
		{
			num ^= IsLowMemoryPlatform.GetHashCode();
		}
		if (SwitchState != ESceneBlockSwithState.BstateAll)
		{
			num ^= SwitchState.GetHashCode();
		}
		num ^= ((object)downloadResourceQuestId_).GetHashCode();
		if (XboxUserId.Length != 0)
		{
			num ^= XboxUserId.GetHashCode();
		}
		if (XboxOnlineId.Length != 0)
		{
			num ^= XboxOnlineId.GetHashCode();
		}
		if (XboxAccountId.Length != 0)
		{
			num ^= XboxAccountId.GetHashCode();
		}
		if (XboxSocialState != 0)
		{
			num ^= XboxSocialState.GetHashCode();
		}
		if (XstsToken.Length != 0)
		{
			num ^= XstsToken.GetHashCode();
		}
		if (GradedResourceVersion.Length != 0)
		{
			num ^= GradedResourceVersion.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Account.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Account);
		}
		if (LoginTraceId.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(LoginTraceId);
		}
		if (Token.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Token);
		}
		if (AppVersion.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(AppVersion);
		}
		if (LauncherVersion.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(LauncherVersion);
		}
		if (ResourceVersion.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(ResourceVersion);
		}
		if (clientBasicInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)ClientBasicInfo);
		}
		if (devLoginCheckData_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)DevLoginCheckData);
		}
		if (publicResourceVersionInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PublicResourceVersionInfo);
		}
		if (aceBlackProductAccountInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)AceBlackProductAccountInfo);
		}
		if (PushIsOpen)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(PushIsOpen);
		}
		if (GeTuiDeviceId.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(GeTuiDeviceId);
		}
		if (PsnUserId.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(PsnUserId);
		}
		if (PsnOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(PsnOnlineId);
		}
		if (PsnAccountId.Length != 0)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteString(PsnAccountId);
		}
		if (FightDataDigest.Length != 0)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteString(FightDataDigest);
		}
		if (PsnSocialState != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(PsnSocialState);
		}
		if (FsmVersion != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(FsmVersion);
		}
		if (ConfirmQuestResource)
		{
			output.WriteRawTag((byte)160, (byte)1);
			output.WriteBool(ConfirmQuestResource);
		}
		if (QuestResourceState != 0)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt32(QuestResourceState);
		}
		if (IsLowMemoryPlatform)
		{
			output.WriteRawTag((byte)176, (byte)1);
			output.WriteBool(IsLowMemoryPlatform);
		}
		if (SwitchState != ESceneBlockSwithState.BstateAll)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteEnum((int)SwitchState);
		}
		downloadResourceQuestId_.WriteTo(ref output, _repeated_downloadResourceQuestId_codec);
		if (XboxUserId.Length != 0)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteString(XboxUserId);
		}
		if (XboxOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteString(XboxOnlineId);
		}
		if (XboxAccountId.Length != 0)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteString(XboxAccountId);
		}
		if (XboxSocialState != 0)
		{
			output.WriteRawTag((byte)224, (byte)1);
			output.WriteInt32(XboxSocialState);
		}
		if (XstsToken.Length != 0)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteString(XstsToken);
		}
		if (GradedResourceVersion.Length != 0)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteString(GradedResourceVersion);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Account.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Account);
		}
		if (LoginTraceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoginTraceId);
		}
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (AppVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AppVersion);
		}
		if (LauncherVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LauncherVersion);
		}
		if (ResourceVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourceVersion);
		}
		if (clientBasicInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientBasicInfo);
		}
		if (devLoginCheckData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DevLoginCheckData);
		}
		if (publicResourceVersionInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PublicResourceVersionInfo);
		}
		if (aceBlackProductAccountInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AceBlackProductAccountInfo);
		}
		if (PushIsOpen)
		{
			num += 2;
		}
		if (GeTuiDeviceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GeTuiDeviceId);
		}
		if (PsnUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnUserId);
		}
		if (PsnOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnOnlineId);
		}
		if (PsnAccountId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PsnAccountId);
		}
		if (FightDataDigest.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FightDataDigest);
		}
		if (PsnSocialState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PsnSocialState);
		}
		if (FsmVersion != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FsmVersion);
		}
		if (ConfirmQuestResource)
		{
			num += 3;
		}
		if (QuestResourceState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(QuestResourceState);
		}
		if (IsLowMemoryPlatform)
		{
			num += 3;
		}
		if (SwitchState != ESceneBlockSwithState.BstateAll)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)SwitchState);
		}
		num += downloadResourceQuestId_.CalculateSize(_repeated_downloadResourceQuestId_codec);
		if (XboxUserId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XboxUserId);
		}
		if (XboxOnlineId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XboxOnlineId);
		}
		if (XboxAccountId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XboxAccountId);
		}
		if (XboxSocialState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(XboxSocialState);
		}
		if (XstsToken.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XstsToken);
		}
		if (GradedResourceVersion.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GradedResourceVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoginRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Account.Length != 0)
		{
			Account = other.Account;
		}
		if (other.LoginTraceId.Length != 0)
		{
			LoginTraceId = other.LoginTraceId;
		}
		if (other.Token.Length != 0)
		{
			Token = other.Token;
		}
		if (other.AppVersion.Length != 0)
		{
			AppVersion = other.AppVersion;
		}
		if (other.LauncherVersion.Length != 0)
		{
			LauncherVersion = other.LauncherVersion;
		}
		if (other.ResourceVersion.Length != 0)
		{
			ResourceVersion = other.ResourceVersion;
		}
		if (other.clientBasicInfo_ != null)
		{
			if (clientBasicInfo_ == null)
			{
				ClientBasicInfo = new ClientBasicInfo();
			}
			ClientBasicInfo.MergeFrom(other.ClientBasicInfo);
		}
		if (other.devLoginCheckData_ != null)
		{
			if (devLoginCheckData_ == null)
			{
				DevLoginCheckData = new DevLoginCheckData();
			}
			DevLoginCheckData.MergeFrom(other.DevLoginCheckData);
		}
		if (other.publicResourceVersionInfo_ != null)
		{
			if (publicResourceVersionInfo_ == null)
			{
				PublicResourceVersionInfo = new PublicResourceVersionInfo();
			}
			PublicResourceVersionInfo.MergeFrom(other.PublicResourceVersionInfo);
		}
		if (other.aceBlackProductAccountInfo_ != null)
		{
			if (aceBlackProductAccountInfo_ == null)
			{
				AceBlackProductAccountInfo = new AceBlackProductAccountInfo();
			}
			AceBlackProductAccountInfo.MergeFrom(other.AceBlackProductAccountInfo);
		}
		if (other.PushIsOpen)
		{
			PushIsOpen = other.PushIsOpen;
		}
		if (other.GeTuiDeviceId.Length != 0)
		{
			GeTuiDeviceId = other.GeTuiDeviceId;
		}
		if (other.PsnUserId.Length != 0)
		{
			PsnUserId = other.PsnUserId;
		}
		if (other.PsnOnlineId.Length != 0)
		{
			PsnOnlineId = other.PsnOnlineId;
		}
		if (other.PsnAccountId.Length != 0)
		{
			PsnAccountId = other.PsnAccountId;
		}
		if (other.FightDataDigest.Length != 0)
		{
			FightDataDigest = other.FightDataDigest;
		}
		if (other.PsnSocialState != 0)
		{
			PsnSocialState = other.PsnSocialState;
		}
		if (other.FsmVersion != 0)
		{
			FsmVersion = other.FsmVersion;
		}
		if (other.ConfirmQuestResource)
		{
			ConfirmQuestResource = other.ConfirmQuestResource;
		}
		if (other.QuestResourceState != 0)
		{
			QuestResourceState = other.QuestResourceState;
		}
		if (other.IsLowMemoryPlatform)
		{
			IsLowMemoryPlatform = other.IsLowMemoryPlatform;
		}
		if (other.SwitchState != ESceneBlockSwithState.BstateAll)
		{
			SwitchState = other.SwitchState;
		}
		downloadResourceQuestId_.Add((IEnumerable<int>)other.downloadResourceQuestId_);
		if (other.XboxUserId.Length != 0)
		{
			XboxUserId = other.XboxUserId;
		}
		if (other.XboxOnlineId.Length != 0)
		{
			XboxOnlineId = other.XboxOnlineId;
		}
		if (other.XboxAccountId.Length != 0)
		{
			XboxAccountId = other.XboxAccountId;
		}
		if (other.XboxSocialState != 0)
		{
			XboxSocialState = other.XboxSocialState;
		}
		if (other.XstsToken.Length != 0)
		{
			XstsToken = other.XstsToken;
		}
		if (other.GradedResourceVersion.Length != 0)
		{
			GradedResourceVersion = other.GradedResourceVersion;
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
				Id = input.ReadInt32();
				break;
			case 18u:
				Account = input.ReadString();
				break;
			case 26u:
				LoginTraceId = input.ReadString();
				break;
			case 34u:
				Token = input.ReadString();
				break;
			case 42u:
				AppVersion = input.ReadString();
				break;
			case 50u:
				LauncherVersion = input.ReadString();
				break;
			case 58u:
				ResourceVersion = input.ReadString();
				break;
			case 66u:
				if (clientBasicInfo_ == null)
				{
					ClientBasicInfo = new ClientBasicInfo();
				}
				input.ReadMessage((IMessage)(object)ClientBasicInfo);
				break;
			case 74u:
				if (devLoginCheckData_ == null)
				{
					DevLoginCheckData = new DevLoginCheckData();
				}
				input.ReadMessage((IMessage)(object)DevLoginCheckData);
				break;
			case 82u:
				if (publicResourceVersionInfo_ == null)
				{
					PublicResourceVersionInfo = new PublicResourceVersionInfo();
				}
				input.ReadMessage((IMessage)(object)PublicResourceVersionInfo);
				break;
			case 90u:
				if (aceBlackProductAccountInfo_ == null)
				{
					AceBlackProductAccountInfo = new AceBlackProductAccountInfo();
				}
				input.ReadMessage((IMessage)(object)AceBlackProductAccountInfo);
				break;
			case 96u:
				PushIsOpen = input.ReadBool();
				break;
			case 106u:
				GeTuiDeviceId = input.ReadString();
				break;
			case 114u:
				PsnUserId = input.ReadString();
				break;
			case 122u:
				PsnOnlineId = input.ReadString();
				break;
			case 130u:
				PsnAccountId = input.ReadString();
				break;
			case 138u:
				FightDataDigest = input.ReadString();
				break;
			case 144u:
				PsnSocialState = input.ReadInt32();
				break;
			case 152u:
				FsmVersion = input.ReadInt32();
				break;
			case 160u:
				ConfirmQuestResource = input.ReadBool();
				break;
			case 168u:
				QuestResourceState = input.ReadInt32();
				break;
			case 176u:
				IsLowMemoryPlatform = input.ReadBool();
				break;
			case 184u:
				SwitchState = (ESceneBlockSwithState)input.ReadEnum();
				break;
			case 192u:
			case 194u:
				downloadResourceQuestId_.AddEntriesFrom(ref input, _repeated_downloadResourceQuestId_codec);
				break;
			case 202u:
				XboxUserId = input.ReadString();
				break;
			case 210u:
				XboxOnlineId = input.ReadString();
				break;
			case 218u:
				XboxAccountId = input.ReadString();
				break;
			case 224u:
				XboxSocialState = input.ReadInt32();
				break;
			case 242u:
				XstsToken = input.ReadString();
				break;
			case 250u:
				GradedResourceVersion = input.ReadString();
				break;
			}
		}
	}
}
