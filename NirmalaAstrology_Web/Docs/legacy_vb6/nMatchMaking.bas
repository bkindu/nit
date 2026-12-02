Attribute VB_Name = "nMatch_Making"
Option Explicit
    
    Dim iVarSeKanyaRasiSankhya As Integer
    Dim iBhakut As Integer, iTaraNum_M As Integer, iTaraNum_F As Integer
    Dim sBhakoot As String, sTaraName(10) As String
    Dim dGunModi(10) As Double, dGunNrml(10) As Double, dTotGunPariharYukt As Double
    Dim sFault_Koot(8) As String
    
    'Male & Female Variables
    Dim dtBirth_M As Date, dtBirth_F As Date
    Dim dBirthTime_M As Double, dBirthTime_F As Double
    
    Dim sNativeName_M As String, sBirthDt_M As String, sBirthTime_M As String, sBirthPlace_M As String
    Dim sNativeName_F As String, sBirthDt_F As String, sBirthTime_F As String, sBirthPlace_F As String
    
    Dim dPlt_Male(10) As Double, dPltS_Male(10) As Double
    Dim dPlt_Fem(10) As Double, dPltS_Fem(10) As Double
    
    Dim iUA_M(8) As Integer, iUA_F(8) As Integer, iNavamsa_M As Integer
    Dim iVM_M(8) As Integer, iVM_F(8) As Integer, iNavamsa_F As Integer

    Dim iRasi_M(10) As Integer, iHsOfPlt_M(10) As Integer, iHsOfPltFrMoon_M(10) As Integer
    Dim iRasi_F(10) As Integer, iHsOfPlt_F(10) As Integer, iHsOfPltFrMoon_F(10) As Integer

    Dim sNativeMF As String 'Whether native is male or female
    Dim sChnManglik As String, sChnManglik_F As String
    
    Dim sRashish_Maitri As String, sRashish_Maitri_Nvms As String
    Dim iNakNum_M As Integer, iNakshatarCharan_M As Integer
    Dim iNakNum_F As Integer, iNakshatarCharan_F As Integer

    Dim sRashiName_M As String, sRashiPati_M As String, sNakshatarName_M As String
    Dim sRashiName_F As String, sRashiPati_F As String, sNakshatarName_F As String

    Dim sVaran_M As String, sVashya_M As String, sYoni_M As String, sGana_M As String
    Dim sNadi_M As String, sYunja_M As String, sHansak_M As String, sVargaName_M As String
    Dim sVaran_F As String, sVashya_F As String, sYoni_F As String, sGana_F As String
    Dim sNadi_F As String, sYunja_F As String, sHansak_F As String, sVargaName_F As String

    Dim sDin_Koot As String, sMahendra_Maitri As String, sIstri_Deeragh As String
    Dim sRajju_Maitri As String, sVrg_Maitri As String
    Dim sYunja_Matri As String, sVihaga_Maitri As String, sHansak_Matri As String
    Dim sGender As String, sNak_Gotra As String

    'Manglik-Vichar Variables
    Dim sLgnManglik As String, sLgnManglik_M As String, sLgnManglik_F As String, sManglik_Maitri As String
    Dim ManglikBhang As String

    'Other Variables
    Dim Txt4 As String
    Dim iHsOfPlt(10) As Integer
    
    Dim sSurPuja As String, sGurPuja As String
    Dim dTot_Gun_Normal As Single
    Dim sSaloka As String, sGunFound As String, sGun_Maitri As String

    'Dim ARIES_P, TAURUS_P, GEMINI_P, CANCER_P, LEO_P, VIRGO_P, LIBRA_P, SCORPIO_P, SAGITTARIUS_P, CAPRICORN_P, AQUARIUS_P, PISCES_P As Integer
    Dim HARMONY_OF_MUTUAL_RASHIs As String


Public Sub Kundli_Milaan_Detailed()

    'Match-Making in Detail (Originally coded around 24.09.95)
    '3rd Version in VB.Net on 23-Apr-2011
    '4th version in ASP.net during Mar-2012
    
    '1st Page showing KUNDALI and definitions.
    
    'Customised Settings
    iLM = 28
    iLnl = 90
    iSp1 = 5: iSp2 = 25: iSp3 = 50: iSp4 = 70  'Formatting of Text for 1st Page showing KUNDLI and definitions.
    
    '****************************************************************
    '*         Boy's Rasi-Nakshatra-Definitions & Kundli            *
    '****************************************************************
    Dim dtBirth_M As Date
    Dim dBirthTime_M As Double
    Dim iNakCharan_M As Integer
    
    sNativeName_M = sNativeName
    sBirthPlace_M = sBirthPlace
    
    sBirthDt_M = sBirthDt
    dtBirth_M = dtBirth
    
    sBirthTime_M = sBirthTime
    dBirthTime_M = dBirthTime
    '------------------------------------------------------------

    'Getting AVAK-HORA etc. begins.

    'Longs. of Asc, 9plts, Vakri, Uday available because scope of
    'ary-variables dPlt(1-10), iVM, iUA is page-level.
    For Z = 1 To 10
        dPlt_Male(Z) = dPlt(Z) 'Variable name for Boy's Graha Spasta changed',
        dPltS_Male(Z) = FNQ(dPlt(Z)) 'for differentiating from that of Girl's.

        iRasi_M(Z) = FNTGR(dPltS_Male(Z)) + 1 'Rasi number of planet
        iHsOfPlt_M(Z) = iFNR(iRasi_M(Z) - iRasi_M(1), 12) + 1 'House of planet
        iHsOfPltFrMoon_M(Z) = iFNR(iRasi_M(Z) - iRasi_M(3), 12) + 1

        If Z >= 4 And Z <= 8 Then 'For Manglik Cancellation
            iUA_M(Z) = iUA(Z)
            iVM_M(Z) = iVM(Z)
        End If
    Next Z
    '--------------------------------------------------------------------------
        
    'Rashi, Nakshatra Sangya
    'MALE'S AVAKHORA_CHAKRAM
    Call Hora_Sangya(dPlt(3))

    sNakshatarName_M = sAry(0)
    sYoni_M = sAry(1)
    sGana_M = sAry(2)
    sNadi_M = sAry(3)
    sYunja_M = sAry(4)

    sRashiName_M = sAry(5)
    sRashiPati_M = sAry(6)
    sVaran_M = sAry(7)
    sVashya_M = sAry(8)
    sHansak_M = sAry(9)
    sRashiNameFrom = sAry(10)
    sNameLetter = sAry(11)
    sVargaName_M = sAry(12)
        
    'Calculation of Nakshatra & its Charana
    Txt = Cal_Nak_N_Charan(dPlt(3))
    iNakNum_M = iAry(0)
    iNakCharan_M = iAry(1)
    
    iRasiNum_M = FNTGR(dPltS_Male(3) + 1)

    '****************************************************************
    '*        Girl's Rasi-Nakshatra-Definitions & Kundli            *
    '****************************************************************
    
    '~~~~~~~~~~~~~~~~~~~~~~~
    Close #2
    Open ".\Refill_Match.Txt" For Input As #2
        Input #2, sNativeName_F, sBirthDt_F, dtBirth_F, sBirthTime_F, sBirthTime24Hr, sBirthPlace_F
        Input #2, sNativeName, sBirthDt, sBirthTime, sBirthPlace
    Close #2
    '~~~~~~~~~~~~~~~~~~~~~~~
    
    'Required variable names for executing module named 'Basic_Astronomy'
    sBirthDt = sBirthDt_F
    dtBirth = dtBirth_F
    sBirthTime = sBirthTime_F
    dBirthTime = FNDG(CDbl(sBirthTime24Hr))
    sBirthPlace = sBirthPlace_F

    sTxt = aData_Entry.cmb_Place_F
    
    If sTxt = "" Or InStr(sTxt, ",") = 0 Then
        MsgBox ("Please Select Place of Birth from drop down list")
        aData_Entry.Cmd_OK.Caption = "O&K"
        Exit Sub
        aData_Entry.Show
    End If
    
    Call String_Builder(sTxt, ",")
    sBirthPlace_F = sData(1)
    sCountry = sData(2)
    dLatt = FNDG(sData(3))
    dLong = FNDG(sData(4))
    dTimeZone = FNDG(sData(5))
    sSummerTime = sData(6)
    '-----------------------------------------------------------
    
    'Girl's Birth Data Processing completed and
    'Getting KUNDLI data begins
    '----------------------------------------------------
    
    Call Basic_Astronomy_Calc
    '-----------------------------------------------------------
    
    For Z = 1 To 10
        dPlt_Fem(Z) = dPlt(Z) 'Variable name for Girl's Graha Spasta changed',
        dPltS_Fem(Z) = FNQ(dPlt_Fem(Z)) 'for difference from that of Boy's.

        If Z >= 4 And Z <= 8 Then
            iUA_F(Z) = iUA(Z)
            iVM_F(Z) = iVM(Z)
        End If

        iRasi_F(Z) = FNTGR(dPltS_Fem(Z)) + 1 'Rasi number of planet
        iHsOfPlt_F(Z) = iFNR(iRasi_F(Z) - iRasi_F(1), 12) + 1 'House of planet
        iHsOfPltFrMoon_F(Z) = iFNR(iRasi_F(Z) - iRasi_F(3), 12) + 1
        '(House of planets from Moon)

    Next Z
    '----------------------------------------------------

    'FEMALE's AVAKHORA_CHAKRAM
    '--------------------------------------------------------------------------
        
    'Female's Rashi, Nakshatra Sangya
    Call Hora_Sangya(dPlt(3))

    sNakshatarName_F = sAry(0)
    sYoni_F = sAry(1)
    sGana_F = sAry(2)
    sNadi_F = sAry(3)
    sYunja_F = sAry(4)

    sRashiName_F = sAry(5)
    sRashiPati_F = sAry(6)
    sVaran_F = sAry(7)
    sVashya_F = sAry(8)
    sHansak_F = sAry(9)
    sRashiNameFrom = sAry(10)
    sNameLetter = sAry(11)
    sVargaName_F = sAry(12)
        
    'Female's Calculation of Nakshatra & its Charana
    Txt = Cal_Nak_N_Charan(dPlt(3))
    iNakNum_F = iAry(0)
    iNakshatarCharan_F = iAry(1)
    
    iRasiNum_F = FNTGR(dPltS_Fem(3) + 1)

    '=======================================================================
    
   
    iLen = 45 - Len(sCompanyName) / 2
    Tx = Space(iLen) & sCompanyName
    tt ("                            *********************************")
    tt ("                            *   M A T C H     M A K I N G   *")
    'tt ("                            *********************************")
    'tt ("")
    '    123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890
    '             10        20        30        40       50        60        70        80        90
    tt ("     Astrological compatibility consideration is not only a mere  ancestral practice but")
    tt ("is a way to get the knowledge regarding the nature, features, love and the social commu-")
    tt ("nication features of the people. Unless & until a compatibility is found between the two")
    tt ("persons they can't hold life long relationship happily.Since it is a very difficult task")
    tt ("to get the accurate knowledge of the person's nature etc. before a marriage,  the proven")
    tt ("science of Astrology can definitely help  the two lives a great deal.")
    tt (Replicate("-", iLnl))
    '------------------------------------------------------------------------------------------------
    
    Txt = "": Txt1 = "": Txt2 = "": Txt3 = ""
    iSp1 = 16: iSp2 = 20 'iSp1=Left indent, iSp2=width for answer
    
    tt (Space(iSp1) & Ql("PARTICULAR", iSp2) & Ql(sNativeName_M, iSp2) & Ql(sNativeName_F, iSp2))
'    tt (Space(iSp1) & Ql("==========", iSp2) & Ql("=============", iSp2) & Ql("==============", iSp2))
    
    For Z = 1 To 15
    Txt = Left(CStr(Choose(Z, "DATE OF BIRTH", "TIME OF BIRTH", "PLACE OF BIRTH", "RASHI", _
            "RASHIPATI", "VARNA", "VASYA", "HANSAK", "VARGA", "NAKSHATARA", "CHARAN", _
            "YONI", "GANA", "NADI", "YUNJA")) & Space(iSp2), iSp2)
    
    Txt1 = Left(CStr(Choose(Z, sBirthDt_M, sBirthTime_M, sBirthPlace_M, sRashiName_M, _
            sRashiPati_M, sVaran_M, sVashya_M, sHansak_M, sVargaName_M, sNakshatarName_M, _
            Trim(CStr(iNakCharan_M)), sYoni_M, sGana_M, sNadi_M, sYunja_M)) & Space(iSp2), iSp2)
            
    Txt2 = Left(CStr(Choose(Z, sBirthDt_F, sBirthTime_F, sBirthPlace_F, sRashiName_F, sRashiPati_F, _
            sVaran_F, sVashya_F, sHansak_F, sVargaName_F, sNakshatarName_F, Trim(CStr(iNakshatarCharan_F)), _
            sYoni_F, sGana_F, sNadi_F, sYunja_F)) & Space(iSp2), iSp2)
    
    If Z = 15 Then Txt3 = Txt3 & Space(iSp1) & Txt & Txt1 & Txt2: Exit For
                   Txt3 = Txt3 & Space(iSp1) & Txt & Txt1 & Txt2 & Chr(13)
                   
                   Txt = "": Txt1 = "": Txt2 = ""
    Next Z
    
    tt (Txt3)
    '------------------------------------------------------------------------------------------------
    
    '    123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890
    
    'tt (Space(iLM) & "JANAM LAGAN  KUNDALI OF BOY")
    
    Lag = iRasi_M(1): Sun = iRasi_M(2): Mon = iRasi_M(3): Mar = iRasi_M(4): Mer = iRasi_M(5)
    Jup = iRasi_M(6): Ven = iRasi_M(7): Sat = iRasi_M(8): Rah = iRasi_M(9): Ket = iRasi_M(10)
    
    'iKundaliTabSetting = 7
    
    'tt (Print_Kundli_Sng)
    
    'tt (Space(iLM) & "JANAM LAGAN KUNDALI OF GIRL")
    Lag1 = iRasi_F(1): Sun1 = iRasi_F(2): Mon1 = iRasi_F(3): Mar1 = iRasi_F(4): Mer1 = iRasi_F(5)
    Jup1 = iRasi_F(6): Ven1 = iRasi_F(7): Sat1 = iRasi_F(8): Rah1 = iRasi_F(9): Ket1 = iRasi_F(10)
    
    'tt (Print_Kundli_Sng)
    tt ("BOYs JANAM KUNDALI                                  GIRLs JANAM KUNDALI")
        
    tt (Print2Kundlies)
    
    tt ("") 'Manual adjustment to check end of one page
    '------------------------------------------------------------------------------------------
    Call Milan_Calc
    
    
    If aData_Entry.chk_SaveRecMale.Value = 1 Then
    Open ".\MatchRecMale.Txt" For Append As #2
        Write #2, sNativeName_M, sBirthDt_M, sBirthTime_M, sBirthPlace_M
    Close #2
    End If
    
    Close #2
    If aData_Entry.chk_SaveRecFemale.Value = 1 Then
    Open ".\MatchRecFemale.Txt" For Append As #2
        Write #2, sNativeName_F, sBirthDt_F, sBirthTime_F, sBirthPlace_F
    Close #2
    End If
    
    '------------------------------------------------------------------------------------------
    
'    Call How2Deal_Spouse(iRasiNum_M, iRasiNum_F)
    
    
    If aData_Entry.cbMuhuratNoRsi.Value = 1 Or aData_Entry.cbMuhuratRsiwise.Value = 1 Then
        Load Muhurat
        Call Marriage_Muhuratas(iRasiNum_M, iRasiNum_F, sNativeName_M, sNativeName_F)
    End If

End Sub


Private Sub Milan_Calc()
    'MILAN (Originally coded around 21.10.95)
    
    
    'NOTE FOR CONVERTING CODE TO VB.NET:'
    '1. Put Comment on "Function FindGunaString_FrVB6" and uncomment "FindGunaString_FrVBdotNet"
    '2. Comment/Rewrite DataBase Handling Initial Code. Import System.Data.OleDb in VB.net
    '3. Find & Replace FNTGR, FNR, iFNR, Replicate with f.....
    '4. Comment "Call Display_1stPage"
    '--------------------------------------------------------------------
    
    'DataBase Handling Initial Code
    sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" _
                       & sFilePath & "\Indu.mdb;Persist Security Info=False"
    
    '--------------------------------------------------------------------
    'Comment for Vb.net
    Set conn = New ADODB.Connection
    Set rsPlaceSub = New ADODB.Recordset
    conn.Open sConnectionString
    '--------------------------------------------------------------------
    
    Dim iRow_DataFile As Integer, iCol_DataFile As Integer 'For finding value from matrix of 36x36
    Dim sPrefix, sSuffix As String
    
    Dim sGunStr As String, sNadiParihar(6) As String, sBhakutParihar(4) As String
    Dim sGanaParihar(1) As String, sRasisMatriParihar(5) As String, sVasyaParihar(1) As String
    Dim sYoniParihar(1) As String, sVarnaParihar(1) As String, sTaraParihar(1) As String
    
    Dim sGun(36, 36) As String
    '---------------------------------------------------------------------

    'TARA - Calculations to find Tara-Number and Tara-Name
    sBhakoot = ""
    sGunStr = ""

    'Assigning values to variables
    sTaraName(1) = "JANAM": sTaraName(2) = "SAMPAT": sTaraName(3) = "VIPAT"
    sTaraName(4) = "KSHEM": sTaraName(5) = "PRATYARI": sTaraName(6) = "SADHAK"
    sTaraName(7) = "VADH": sTaraName(8) = "MAITAR": sTaraName(9) = "ATIMAITAR"

    'Var Ke Nakshatar se Kanya ke Nakshatar tak gin kar jo sankhya aaye, vah oopar
    'likhe anusar Var Ki tara sankhya hogi
    'JANAM  BHA  ADI   NABHAM   YAVAT   SANKHYAIV NAVTASTITA
    'TARA TATRA ADYA PANCHA DVI TRI SANKHYAA NA SHUBH PRADAH
    'Granth: Brihad-Jyotish-Saar, Adhyay: AVAKHADA CHAKRODHAR, Salok:19, Page:47
    'Salok stand for Muhurta. So, for Milaan purpose, we will use birth Nak. of Var & Kanya.

    iTaraNum_F = iNakNum_M - iNakNum_F + 1

    If iTaraNum_F < 1 Then
        iTaraNum_F = (iTaraNum_F + 27)
    End If
    iTaraNum_F = iTaraNum_F Mod 9
    If iTaraNum_F = 0 Then iTaraNum_F = 9

    'Kanya Ke Nakshatar se Var ke Nakshatar tak ginane par Kanya ki Tara Sankhya hui
    iTaraNum_M = iNakNum_F - iNakNum_M + 1

    If iTaraNum_M < 1 Then
        iTaraNum_M = (iTaraNum_M + 27) Mod 9
    End If

    iTaraNum_M = iTaraNum_M Mod 9
    If iTaraNum_M = 0 Then iTaraNum_M = 9
    '----------------------------------------

    'BHAKOOT - Calculation to find Bhakoot Name (Rashi Koot)
    iBhakut = iFNR(iRasiNum_M - iRasiNum_F, 12) + 1
    sBhakoot = CStr(Choose(iBhakut, "SAMSAPTAK", "DVIRDVADAS", "TRAIKADAS", "TRAIKADAS", _
    "CHATURDAS", "NAVPANCHAK", "SADASTAK", "SADASTAK", "SAMSAPTAK", "NAVPANCHAK", "CHATURDAS", "DVIRDVADAS"))
    '----------------------------------------

    'Finding ROW & COLUMN of data matrix (36 x 36) of Matching-Points
    '(Milaan ke Gun found in Panchangs etc)
    'Rasi=12, Nak=27, Charan4. 36 column x 36 column.
    iX = 1
    iY = 1
    'Ganit men, sathool uttar nikaalne ke baad, uttar adhik sahi
    'karne ke liye kuchh SANSKAAR kiya jata hai. English men ise Correction kahte hain.

    If iRasiNum_F > 4 Then iY = 2
    If iRasiNum_M > 4 Then iX = 2
    If iRasiNum_M > 8 Then iX = 3
    If iRasiNum_F > 8 Then iY = 3

    iCol_DataFile = iRasiNum_M + iNakNum_M - iX
    iRow_DataFile = iRasiNum_F + iNakNum_F - iY

    '============  Reading data of master matrix of GUNAS ========================
    sGunStr = FindGunaString_FrVb6(iRow_DataFile, iCol_DataFile)
    'sGunStr = FindGunaString_FrVbdotNet(iRow_DataFile, iCol_DataFile)
    
    'Formatting ASHAT KOOT MATRI GUNAS
    dTotGunPariharYukt = 0
    dTot_Gun_Normal = 0
    '--------------------------------------------------------------------

    'NAVAMSA MAITRI BEING CHECKED ***
    iNavamsa_M = FNTGR((FNR(9 * dPlt(3), 360) / 30) + 1) 'Girl's Navamsa Rasi
    iNavamsa_F = FNTGR((FNR(9 * dPlt_Male(3), 360) / 30) + 1) 'Boy's Navamsa Rasi
    'iNavamsa_M, iNavamsa_F are stored for displaying Navamsa lords of Girl and Boy in Report

    sRashish_Maitri_Nvms = Rashish_Matri(iNavamsa_M, iNavamsa_F)

    'RASHI MAITRI BEING CHECKED
    sRashish_Maitri = Rashish_Matri(iRasiNum_F, iRasiNum_F)
    '-----------------------------------------------------------------

    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 8
        Txt = Mid(sGunStr, Z, 1)

        If Txt = "A" Then
            dX = 0.5
        ElseIf Txt = "9" Then
            dX = 1.5
        Else
            dX = CDbl(Txt)
        End If

        dGunModi(Z) = dX 'Gun will be corrected through forthcoming Cancellations/modification
        dGunNrml(Z) = dX 'Gun as normal system (Assigning for the first time)
        '-----------------------------------------------------------------

        'VARIOUS PARIHARS
        'Panchang Divakar 2007-08, Page-160 : Rohini, Mrig, Ardra, Jyestha, Kritika
        'Not taken by me: Pusya, Shrawan, Revati, U.Bhad  in nakshatron men janme Var-Kanya ko Nadi
        'Dosh nahin lagta hai.

        'See Martand (Kurali) Jantari 1983-84, Page-19/20
        'NADI DOSH PARIHARS (8 Gun)

        Select Case Z
            Case 8
                If dGunNrml(8) = 0 Then
                    '1st Nadi-Parihar
                    'Var evam Kanya ka janam ek hi Nakshatar ke bhinn-Bhinn charanon men ho.
                    If iNakNum_M = iNakNum_F And _
                    iNakshatarCharan_M <> iNakshatarCharan_F Then

                        dGunModi(8) = 4
                        sNadiParihar(1) = "Y"
                    End If

                    '2nd Nadi-Parihar
                    'Var-Kanya ki Rashi ek ho parantu Nakshatar Bhinn-Bhinn hon.
                    If iRasiNum_M = iRasiNum_F And _
                    iNakNum_M <> iNakNum_F Then

                        dGunModi(8) = 4
                        sNadiParihar(2) = "Y"
                    End If
                    '-------------------------

                    '3rd Nadi-Parihar
                    'Var-Kanya ke Nakshatar ek hon parantu Rashiyan Bhinn-Bhinn hon.
                    If iNakNum_M = iNakNum_F And _
                    iRasiNum_M <> iRasiNum_F Then

                        dGunModi(8) = 4
                        sNadiParihar(3) = "Y"
                    End If
                    '-------------------------

                    '4th Nadi-Parihar
                    'Muhurta-Chintamani, Adhyaya-6, Salok-34, Page-353
                    'Var ka charan 1, Kanya ka charan 4 ho to paad-vedh hoga. Isee parkar yadi
                    'Var ka charan 2, Kanya ka charan 3 ho to paad-vedh hoga.
                    'Ise ulta Bhee samajha jaye (Arthat 1-4, 2-3 from girl also)

                    If (iNakshatarCharan_M = 1 And iNakshatarCharan_F <> 4) Or _
                    (iNakshatarCharan_M = 4 And iNakshatarCharan_F <> 1) Or _
                    (iNakshatarCharan_M = 2 And iNakshatarCharan_F <> 3) Or _
                    (iNakshatarCharan_M = 3 And iNakshatarCharan_F <> 2) Then
                        dGunModi(8) = 4
                        sNadiParihar(4) = "Y"
                    End If
                End If
                '============== PARIHARS OTHER THAN NADI ====================================

            Case 7
                '********** sBhakoot DOSH PARIHARS (7 Gun) ************
                If Z >= 7 Then 'Perhaps there is no >7
                    '1. If sBhakoot is Zero and Nadi is OK
                    If dGunNrml(7) = 0 Then
                        If (sRashish_Maitri = "YES" Or _
                            sRashish_Maitri_Nvms = "YES") And _
                            dGunNrml(8) > 0 Then

                            dGunModi(7) = 3.5
                            sBhakutParihar(1) = "Y"
                        End If
                    End If
                End If


                If dGunNrml(7) = 0 Then 'Yadi sBhakoot Gun Sakhya shoonya ho to check No.2,3,4 ke baad Endif hoga
                    '2. SAD-ASHTAK DOSHA
                    '   1-8, 2-7, 3-10, 4-9, 5-12, 6-11 Adi mitar rashiyon ka Sadastak shubh hota hai
                    'Var se kanya tak aur Kanya se Var tak donon ko check kiya
                    If sBhakoot = "SADASTAK" Then
                        If (iRasiNum_F = 1 And iRasiNum_F = 8) Or (iRasiNum_F = 2 And iRasiNum_F = 7) Or _
                           (iRasiNum_F = 3 And iRasiNum_F = 10) Or (iRasiNum_F = 4 And iRasiNum_F = 9) Or _
                           (iRasiNum_F = 5 And iRasiNum_F = 12) Or (iRasiNum_F = 6 And iRasiNum_F = 11) Or _
                           (iRasiNum_F = 1 And iRasiNum_F = 8) Or (iRasiNum_F = 2 And iRasiNum_F = 7) Or _
                           (iRasiNum_F = 3 And iRasiNum_F = 10) Or (iRasiNum_F = 4 And iRasiNum_F = 9) Or _
                           (iRasiNum_F = 5 And iRasiNum_F = 12) Or (iRasiNum_F = 6 And iRasiNum_F = 11) Then
                            dGunModi(7) = 3.5
                            sBhakutParihar(2) = "Y"
                        End If
                    End If

                    '3. NAV-PANCHAK DOSHA
                    'VARASAYA PANCHAME KANYA, KANYAYAM NAVME VARAH, ETAT TRIKONAKAM GRAHAYAM PUTARPAUTRA SUKHAVAHAM
                    'Var Se Kanya ki Rashi Panchavin ho (aur Kanya ki Rashi se Var ki Rashi Navam ho) to
                    'yah Nav-Panchak Grahaya hai
                    'Brihajyotish Sara, Jalandhar Jantri 2007-08, Page-160
                    'Not taken by me : 12-4, 8-4, 3-11, 6-10 : ye char Nav-Panchaks viveshtaya tayajaya hain
                    If sBhakoot = "NAVPANCHAK" Then
                        iVarSeKanyaRasiSankhya = iRasiNum_F - iRasiNum_F
                        If iVarSeKanyaRasiSankhya < 1 Then iVarSeKanyaRasiSankhya = iVarSeKanyaRasiSankhya + 12
                        If iVarSeKanyaRasiSankhya = 4 Then
                            dGunModi(7) = 3.5
                            sBhakutParihar(3) = "Y"
                        End If
                    End If

                    '4. DVI-R-DVADASH DOSHA
                    'Var ki Rashi se Kanya ki Rashi Barhavin ho to vah Dhanvati aur Pati-Priya hoti hai
                    'yah Dri-R-Dvadash Grahaya hai
                    'Brihajyotish Sara, Jalandhar Jantri 2007-08, Page-160

                    'Not taken by me : 1-2, 3-4, 5-6, 7-8, 9-10, 11-12 Rashiyon ka Dvi-r-Dvadas Shatru Dvi-r-Dvadas hai aur Anishatkar hai.
                    'Not taken by me : 5-6 Dvi-r-Dvadas Sbhuh hai    - Muhurta Martand (Jalandhar Jantri, Page-160)
                    If sBhakoot = "DVIRDVADAS" Then
                        If iVarSeKanyaRasiSankhya = 11 Then
                            dGunModi(7) = 3.5
                            sBhakutParihar(4) = "Y"
                        End If
                    End If
                End If 'This endif stand for overall If-Endif condition for sBhakoot Parihar (But for 1st check)

            Case 6
                '********** GANA DOSH PARIHARS (6 Gun) ************

                If dGunNrml(6) < 6 And (sRashish_Maitri = "YES" Or sRashish_Maitri_Nvms = "YES") Then
                    If dGunNrml(6) = 0 Then
                        dGunModi(6) = 3
                    ElseIf dGunModi(6) = 1 Then
                        dGunModi(6) = 4
                    ElseIf dGunModi(6) = 5 Then
                        dGunModi(6) = 6
                    End If
                    sGanaParihar(1) = "Y"
                End If

            Case 5
                '********RASHI-PATI DOSH PARIHARS (Grah Maitri)    (5 Gun) ************

                If Z = 7 Then       'If sBhakoot is OK only then this condition applies
                    If dGunNrml(5) < 5 And dGunNrml(7) = 7 Then
                        If dGunNrml(5) = 0 Then
                            dGunModi(5) = 2.5
                        ElseIf dGunNrml(5) = 0.5 Then
                            dGunModi(5) = 3
                        ElseIf dGunNrml(5) = 1 Then
                            dGunModi(5) = 3.5
                        ElseIf dGunNrml(5) = 3 Then
                            dGunModi(5) = 4.5
                        ElseIf dGunNrml(5) = 4 Then
                            dGunModi(5) = 5
                        End If
                        sRasisMatriParihar(1) = "Y"
                    End If
                End If

            Case 4
                '*************** YONI DOSH (4 Gun)**********************************

                'Rashish Maitri or Navamsha Maitri cancels Yoni Dosh
                If Z = 4 Then
                    If dGunNrml(4) = 0 And (sRashish_Maitri = "YES" Or sRashish_Maitri_Nvms = "YES") Then
                        dGunModi(4) = 2
                        sYoniParihar(1) = "Y"
                    End If
                End If

            Case 3
                'TARA DOSH (3 Gun)
                'Rashish Maitri cancels Tara Dosh
                If Z = 3 Then
                    If dGunNrml(3) = 0 And (sRashish_Maitri = "YES" Or sRashish_Maitri_Nvms = "YES") Then
                        dGunModi(3) = 1.5
                        sTaraParihar(1) = "Y"
                    End If
                End If

            Case 2
                'VASYA DOSH (2 Gun)
                'Rashish Maitri cancels Vasya Dosh
                If Z = 2 Then
                    If dGunNrml(2) = 0 And (sRashish_Maitri = "YES" Or sRashish_Maitri_Nvms = "YES") Then
                        dGunModi(2) = 1
                        sVasyaParihar(1) = "Y"
                    End If
                End If

            Case 1
                '-----------
                'VARNA-DOSH (1 Gun) : If there is Varna Dosh but Rashish Maitri prevails, Dosh is cancelled.
                'Not taken by me : If Varna (Jati) of Rashish of Boy is up than Rashish of Kanya (Panchang Divakar 2007-08, Page-160)

                If Z = 1 And dGunNrml(1) = 0 Then
                    If sRashish_Maitri = "YES" Or sRashish_Maitri_Nvms = "YES" Then
                        dGunModi(1) = 0.5
                        sVarnaParihar(1) = "Y"
                    End If
                End If
                '-----------
        End Select
        dTot_Gun_Normal = dTot_Gun_Normal + dGunNrml(Z)

    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@ For-Next Loop Ends here

    For Z = 1 To 8
        If dGunNrml(Z) = 0 Then
            sFault_Koot(Z) = "Yes" 'Dosha is present, if score is zero.
        Else
            sFault_Koot(Z) = "No"
        End If
    Next Z
    '----------------------------------------------------------------------------------
    
    dTotGunPariharYukt = dGunModi(1) + dGunModi(2) + dGunModi(3) + dGunModi(4) + _
                      dGunModi(5) + dGunModi(6) + dGunModi(7) + dGunModi(8)
    '=================================================================================
    
    'DISPLAY OF 1ST PAGE Starts from here
    
    Call Display_1stPage

    '=================================================================================
    
    sPrefix = " Guna-Number in this compatibility result of this boy and this girl suggests"
    tt ("GUNA MATCHING")
    'tt ("=============")
    '1.VARNA KOOT
    sSuffix = "Varna of boy & girl : " & sVaran_M & "-" & sVaran_F
    tt ("(1)  VARNA shows ego (inferiority or superiority complex) development between  the  partners.")
    If dGunNrml(1) = 1 Then 'If score of Varna is 1
        tt (dGunNrml(1) & sPrefix)
        tt ("excellent adjustment. The girl will treat the boy with respect and  the  boy  will treat")
        tt ("the girl with affection. " & sSuffix)
    ElseIf dGunNrml(1) = 0 Then 'If score of Varna is 0
        tt (dGunNrml(1) & sPrefix)
        tt ("tendency of ego-clashes. " & sSuffix)
    End If

    '2.VASHYA KOOT
    sSuffix = "Vashya of boy & girl : " & sVashya_M & "-" & sVashya_F
    tt ("(2)  VASHYA shows  the  saturation of mutual attraction and affection between this couple.")
    tt ("(Prasna Marg, P416)")
    '----------------------------------------

    If dGunNrml(2) = 2 Then 'If score of VASHYA is 2
        tt (dGunNrml(2) & sPrefix)
        tt ("excellent outcomes.  Boy is made for the girl and " & _
             "girl is made for this boy from heaven.")
        tt (sSuffix)
    ElseIf dGunNrml(2) = 1 Then 'If score of VASHYA is 1
        tt (dGunNrml(2) & sPrefix)
        tt ("very normal effects. Nothing exceeding in this sense. " & sSuffix)
    ElseIf dGunNrml(2) = 0.5 Or dGunNrml(2) = 0 Then 'If score of VASHYA is 0.5 or 0
        tt (dGunNrml(2) & sPrefix)
        tt ("less likely to have respect for the spouse's views, opinions, etc. This factor may cause")
        tt ("conflicts at many times. " & sSuffix)
    End If
    '----------------------------------------

    '3.TARA KOOT
    sSuffix = "Tara of boy & girl : " & sTaraName(iTaraNum_M) & "-" & sTaraName(iTaraNum_F)
    tt ("(3)  TARA shows the physical-mental health and well-being of the couple.")
    '----------------------------------------

    If dGunNrml(3) = 3 Then 'If score of TARA is 3
        tt (dGunNrml(3) & sPrefix)
        tt ("both of you will live long enjoying good health." & sSuffix)
    ElseIf dGunNrml(3) = 1.5 Then 'If score of TARA is 1.5
        tt (dGunNrml(3) & sPrefix)
        tt ("health of your partner may cause concern from time-to-time. " & sSuffix)
    ElseIf dGunNrml(3) = 0 Then 'If score of TARA is 0
        tt (dGunNrml(3) & sPrefix)
        tt ("health of your partner may cause worry occasionally." & sSuffix)
    End If
    '----------------------------------------

    '4.YONI KOOT
    sSuffix = "Yoni of boy & girl : " & sYoni_M & "-" & sYoni_F
    tt ("(4)  YONI shows biological compatibility and gratification between " & _
        "the partners.")
    '----------------------------------------

    If dGunNrml(4) = 4 Then 'If score of YONI is 4
        tt (dGunNrml(4) & sPrefix)
        tt ("outstanding compatibility and perfect satisfaction between this couple.")
        tt (sSuffix)
    ElseIf dGunNrml(4) = 3 Then 'If score of YONI is 3
        tt (dGunNrml(4) & sPrefix)
        tt ("comparatively good compatibility and satisfaction between this couple.")
        tt (sSuffix)
    ElseIf dGunNrml(4) = 2 Then 'If score of YONI is 2
        tt (dGunNrml(4) & sPrefix)
        tt ("fair degree of compatibility and satisfaction. " & sSuffix)
    ElseIf dGunNrml(4) = 1 Then 'If score of YONI is 1
        tt (dGunNrml(4) & sPrefix)
        tt ("less amount of compatibility and possibility of occasional trifles." & sSuffix)
    ElseIf dGunNrml(4) = 0 Then 'If score of YONI is 0
        tt (dGunNrml(4) & sPrefix)
        tt ("least amount of compatibility and there may be possibility of  frequent quarrels.")
        tt (sSuffix)
    End If
    '----------------------------------------

    '5.RASHISH KOOT
    sSuffix = "Rashi-Swami of boy & girl : " & sRashiPati_M & "-" & sRashiPati_F
    tt ("(5)  RASHISH shows intellectual level and spiritual plane of " & _
        "existence of boy and girl.")
    '----------------------------------------

    If dGunNrml(5) = 5 Then 'If score of RASHISH is 5
        tt (dGunNrml(5) & sPrefix)
        tt ("excellent rapport in respect of  outlook and objective, intellectual level and spiritual")
        tt ("plane. " & sSuffix)
    ElseIf dGunNrml(5) = 4 Then 'If score of RASHISH is 4)
        tt (dGunNrml(5) & sPrefix)
        tt ("good compatibility   in   respect   of   outlook  and  objective, intellectual level and spiritual plane. " & sSuffix)
    ElseIf dGunNrml(5) = 3 Then 'If score of RASHISH is 3
        tt (dGunNrml(5) & sPrefix)
        tt ("normal rapport in respect of outlook & objective, intellectual level and spiritual plane " & sSuffix)
    ElseIf dGunNrml(5) = 2 Then 'If score of RASHISH is 2
        tt (dGunNrml(5) & sPrefix)
        tt ("fair degree of compatibility in respect of outlook and objective, intellectual level and")
        tt ("spiritual plane (although with occasionally arising minor differences). " & sSuffix)
    ElseIf dGunNrml(5) = 1 Then 'If score of RASHISH is 1
        tt (dGunNrml(5) & sPrefix)
        tt ("major differences in objective and outlook. Both of you are likely to lead conjugal life")
        tt ("in different intellectual & spiritual levels & will less likely be sensitive to the other")
        tt ("partner's feelings. " & sSuffix)
    ElseIf dGunNrml(5) = 0 Then 'If score of RASHISH is 0
        tt (dGunNrml(5) & sPrefix)
        tt ("major differences in objective and outlook. Both of you are likely to lead conjugal life")
        tt ("in different intellectual and spiritual levels.  There are chances of frequent quarrels.")
        tt (sSuffix)
    End If
    '----------------------------------------

    '6.GAN KOOT
    sSuffix = "Gana of boy & girl : " & sGana_M & "-" & sGana_F
    tt ("(6)  GAN shows the moody characteristics.")
    If dGunNrml(6) = 6 Then 'If score of GAN is 6
        tt (dGunNrml(6) & sPrefix)
        tt ("excellent temperamental adaptation. " & sSuffix)
    ElseIf dGunNrml(6) = 5 Then 'If score of GAN is 5
        tt (dGunNrml(6) & sPrefix)
        tt ("very good temperamental adaptation. " & sSuffix)
    ElseIf dGunNrml(6) = 1 Then 'If score of GAN is 1
        tt (dGunNrml(6) & sPrefix)
        tt ("fair amount of temperamental adaptation. " & sSuffix)
    ElseIf dGunNrml(6) = 0 Then 'If score of GAN is 0
        tt (dGunNrml(6) & sPrefix)
        tt ("possibility of frequent temperamental clashes. " & sSuffix)
    End If

    '7. Bhakoot KOOT
    sSuffix = "sBhakoot of boy & girl (for both) is : " & sBhakoot
    tt ("(7)  sBhakoot shows growth of the family (both of you and progeny), " & _
        "family-welfare, etc.")
    tt ("(If there is SAD-ASTAK dosha, death-enemity-separation is feared. In DVIRDVADAS DOSHA")
    tt ("poverty, in NAV-PANCHAM DOSHA childlessness is indicated. Granth:Prasna-Marg,P414)")
    If dGunNrml(7) = 7 Then 'If score of sBhakoot is 1
        tt (dGunNrml(7) & sPrefix)
        tt ("excellent in respect of prospect of offsprings and the general well-being of the family.")
        tt ("One of the offsprings may become a source of fame, pride and joy to the family.")
        tt (sSuffix)
    ElseIf dGunNrml(7) = 0 Then 'If score of sBhakoot is 0
        tt (dGunNrml(7) & sPrefix)
        tt ("growth of family might be hampered or delayed which may be mutually-consented  or result-")
        tt ("ing from circumstantial inconveniences. " & sSuffix)
    End If

    '8.NADI KOOT
    sSuffix = "Nadi of boy & girl is : " & sNadi_M & "-" & sNadi_F
    tt ("(8)  NADI denotes the well-being of physical health and internal metabolic constitution.")
    '----------------------------------------

    If dGunNrml(8) = 8 Then 'If score of NADI is 1
        tt (dGunNrml(8) & sPrefix)
        tt ("since Nadi Koota  accord  exists between the two KUNDLIes, both of  you will enjoy good")
        tt ("health and sound physique. " & sSuffix)
    ElseIf dGunNrml(8) = 0 Then 'If score of NADI is 0
        tt (dGunNrml(8) & sPrefix)
        tt ("the lack of accord of this Koota is viewed with reservation, the couple's lives could be")
        tt ("effected by health problems. " & sSuffix)
    End If
    '----------------------------------------

    'RESULT OF TOTAL GUNAS
    If dTot_Gun_Normal > 15.5 And dTot_Gun_Normal < 18 Then
        sGun_Maitri = "Marginal matching"
        tt ("In this case, " & dTot_Gun_Normal & " gunas are  matching, hence this match is MARGINAL.")
    ElseIf dTot_Gun_Normal <= 15.5 Then
        sGun_Maitri = "Unsuitable"
        tt ("In this case, only " & dTot_Gun_Normal & " gunas are matching,hence this match is not suitable")
    ElseIf dTot_Gun_Normal >= 18 Then
        sGun_Maitri = "Suitable"
        tt ("In this case, " & dTot_Gun_Normal & " gunas are  matching, hence this match is suitable.")
    ElseIf dTot_Gun_Normal > 30 Then
        sGun_Maitri = "Very Good matching"
        tt ("In this case, " & dTot_Gun_Normal & " gunas are  matching, hence this  match is  excellent and")
        tt ("has the power to cancel MANGLIK DOSH etc.")
    End If
    '----------------------------------------

    'MANGLIK VICHAR STARTS
    Call Manglik_Grammar_N_Cancellation

    tt (Replicate("=", iLnl))
    Txt = "OTHER MATCHING TERMS"
    iLen = 45 - Len(Txt) / 2
    tt (Space(iLen) & Txt)
    '------------------------------------

    Call Varaga_Vichar
    Call Yunja_Vichar   'Kisi software men nahin hota hai.
    Call Hansak_Vichar   'samanay paryukat nahin hota.

    'Granthon men se dhoondhe hain, samanay paryukat nahin hote.
    'Inka kram (priority) ka pata nahin.
    Call Rashi_Match
    Call Din_Vichar
    Call Mahender_Vichar
    Call Istri_Deergha_Vichar
    Call Vedha_Vichar
    Call Vihag_Vichar
    Call Istri_Purush_Vichar
    Call Gotra_Vivah_Vichar
    Call Rajju_Vichar
    Call Aaya_Vayaya_Vichar
    '-----------------------------------------------------------------

    tt (Replicate("=", iLnl))
    Txt = "NORMS AND CRITERIA"
    iLen = 45 - Len(Txt) / 2
    tt (Space(iLen) & Txt)
    
    tt ("     If gunas of above 8 Koots (Varna, Vasya, Tara, Yoni, Rashish, Gana, sBhakoot & Nadi) are less than 16 then match is unsuitable,if less than 20 then mediocre and if more than 29 then appreciable as per Saloka :-")
    tt ("     GUNAI SODASBHIRNINDYA MADHYAMA VIMSATISATATHA")
    tt ("     SRESTHAM  TRISADGUNAM  YAVATPRATASTUTROTTAMAM")
    tt ("     However, in usual practice, less than 18 gunas are  considered  as  unsuitable. So, gunas between 15.5 to 18 are taken as MARGINAL.")
    tt ("     According to sage Narad,10 Koots (10+1)x10/2 =55 gunas should be considered. Whereas sage Garga suggests (18+1)x18/2 =171 gunas for 18 Koots(Piyush Dhara Muh.Chintamani P329).")
    tt ("Prasna Marg (Page-431) prescribes 23 suitabilities. But most of the sages have advocated use of 8 Koots. Vashistha, Narad and  others (MC,P328) also propose  suitability of girl with mother-father-brother of boy through use  of  merely Nakshatra. Anyhow, if you wish, whole full horoscopes ought to be matched.")
    tt ("MANGLIK YOGA BASE:")
    tt ("LAGNE VYAYE CHATURTHE CHA SAPTAME VA ASHTAME KUJAH")
    tt ("BHARTARAM NASHYED BHARYA BHARTA BHARYAM VINASHYET(B.Jyotish Sar,Vivah-Prakarna,S-11,P-58")
    tt ("     LAGNE  VYAYE   CHA   PATALE  JAMITRE  KUJE,")
    tt ("     KANYA BHARTUVINASHAY BHARTA KANYA VINASHKAH (Muhurta Sangrah Darpan)")
    tt ("If Mangal is placed in 1st/4th/7th/8th/12th house, Manglik yoga is available  in Kundli.")
    tt ("KUJ DOSVATI DEYA KUJDOSVATE KIL, NAASTI DOSHO NA CHA ANISHATAM DAMPATYOH SUKH  VARDHANAM")
    tt ("If boy (with Manglik yoga) is married to  a  girl  (with  Manglik  yoga),  Manglik Dosha cancels and as a result, many comforts and happiness are indicated in married life")
    '=================================================================================

    tt (Replicate("=", iLnl))
    Txt = "DEEP OBSERVATION AND CANCELLATIONS"
    iLen = 45 - Len(Txt) / 2
    tt (Space(iLen) & Txt)
    '----------------------------------------------------------------------------------

    If sRashish_Maitri_Nvms = "YES" And sRashish_Maitri = "YES" Then
        tt ("     Rasi lords as well as Navamsa lords of the girl & the boy are mutually friends. So, in next lines RASHISI MAITRI means double maitri (navamsas are " & iNavamsa_M & " and " & iNavamsa_F & "respectively.)")
    End If

    If sRashish_Maitri_Nvms = "NO" And sRashish_Maitri = "YES" Then
        tt ("     Rashis of the girl & the boy are matching because Rashi Lords are  mutually friends.")
    End If

    If sRashish_Maitri_Nvms = "YES" And sRashish_Maitri = "NO" Then
        tt ("     Navamsa lords of both the candidates are mutually friends. So in next lines RASHISI MAITRI means NAVAMSA MAITRI. The Navamsas are " & iNavamsa_M & " and " & iNavamsa_F & " respectively.")
    End If

    'General Parihar-Vakya (If Rashis are friendly)
    If sRashish_Maitri_Nvms = "YES" Or sRashish_Maitri = "YES" Then
        tt ("     Rashish Maitri cancels VARAG, VARAN, GAN,YONI,sBhakoot,TARA faults, as per Salokas:-")
        'Copied from Panchang-Divakar Jalandhar, Jantari:2007-08, Page159
        tt ("1.NA VARGA VARNAU NA GANO NA YONI DVIR DVADASE NAIV  SADA  ASTAKE VA")
        tt ("  TARA VIRUDHE  NAV  PANCHAME  VA  MAITRI YADA SAYAT SHUBHDO VIVAHAH")
        '
        tt ("2.RASHISYO  SUHRIDBHAVE  MITRATAVE    VANSHNATHYO")
        tt ("  GANADI DAUSTYEAPYUDVAH PUTRA PAUTRA PRAVARDHANA(Brihad Jyotish Sar,VP,S-38, P66)")
        'Copied from Panchang-Divakar Jalandhar, Jantari:2007-08, Page159
        tt ("3.GANADOSHO YONI  DOSHO  VARANDOSHAH  SADA ASHTAKAM")
        tt ("  CHATVARI NAIV DUSHYANTI RASHI MAITRI YADA  BHAVET")
        'Copied from Panchang-Divakar Jalandhar, Jantari:2007-08, Page159
        tt ("4.RASHI   NATHE   VIRUDHE   API  SABAL  NAVANSKA  ADHIPAU")
        tt ("  TAN MAITRE API CHA KARTAVYA DAHMPAJYOH SHUBHAM ICHHITAH")
    End If
    '----------------------------------------------------------------------------------

    'Nadi-Dosh Parihar
    If sNadiParihar(1) = "Y" Then
        tt ("NADI DOSH has  been  cancelled  and  4  gunas  have  been  added  in   the total because Naksatras of both the candidates are same but Charans are different.")
        GoTo NADI_ENDS
    End If

    If sNadiParihar(2) = "Y" Then
        tt ("NADI DOSH has been cancelled and 4 gunas  have been added in the total because both the Rashis are same but Naksatras of both the candidates are different.")
        GoTo NADI_ENDS
    End If

    If sNadiParihar(3) = "Y" Then
        tt ("NADI DOSH has  been cancelled and 4 gunas  have  been  added in the total instead of '0' because both the Naksatras are same but Rashis are different from each other.")
        GoTo NADI_ENDS
    End If

    If sNadiParihar(4) = "Y" Then
        tt ("NADI DOSH has been cancelled and 4 gunas have been included in the  total instead of '0' because there is no PAAD-VEDHA of Nakshatras.")
        GoTo NADI_ENDS
    End If

    If dGunModi(8) = 0 Then
        tt ("NADI DOSH can not be cancelled as there is no valid Nadi-Dosha cancellation from below, in this case.")
        tt ("(1) Naksatras of both the candidates are same but Charans are different.")
        tt ("(2) Rashis of both are same but Naksatras are different.")
        tt ("(3) Naksatras of both are same but Rashis are different from each other.")
        tt ("(4) There is no PAAD-VEDHA of Nakshatras of boy and girl.")
    End If

NADI_ENDS:

    If sNadiParihar(1) = "Y" Or sNadiParihar(2) = "Y" Or sNadiParihar(3) = "Y" _
                         Or sNadiParihar(4) = "Y" Then
        tt ("RASHAIKYE CHEDBHINNAMRIKSAM DVAYOH SATHAN NAKSATRAIKYE RASHIYUGAMAM TATHAIV")
        tt ("NADI  DOSHO  NA  GANANAM  NA  DOSHO  NAKSATRAIKYE  PADBHEDE  SHUBHAM  SAYAT(B.J.Sar, P68)")
        'Brihad Jyotish Sar, Vivah-Prakarna, Salok-44, P68"
        tt ("RASHAIKYE CHED BHINNAM RIKSAM DVAYOH SAYAT NAKSATRAIKYE RASHI YUGAMAM TATHAIV")
        tt ("NADI  DOSHO  NA  GANANAM  CHA  DOSHO  NAKSATRAIKYE  PAADBHEDE  SHUBHAM  SAYAT(M.C.-P354)")
        'Muhurta Chintamani, Chapter-Vavah Prakarna, Salok-37, Page-354
    End If
    '----------------------------------------------------------------------------------

    'REMARKS OF sBhakoot PARIHAR
    'sRashish_Maitri & Nadi-Shudhi cancels sBhakoot Dosha
    If sBhakutParihar(1) = "Y" Then
        tt ("sBhakoot DOSH stand cancelled as there is RASHISH MAITRI and NADI-SHUDHI  in  this match. Hence," & dGunModi(7) & " gunas have been included in total instead of normal " & dGunNrml(7) & " as per Salok:")
        tt ("EKADHIPATYE RASHISH MAITRYAM  DUSHAT  BHAKUTE")
        tt ("NADI NAKSHATAR SHUDHISCHEDVIVAHA SHUBHADSATDA (Brihad Jyotish Sar P66)")
        'Tx = Tx &chr(13) & "Ekadhipatye Rashish Maitryam  Dushat  Bhakute"
    ElseIf sBhakutParihar(2) = "Y" Then
        tt ("sBhakoot DOSH stand cancelled as lords of present SAD-ASHTAK forming  Rashis  are  either same planet or are friendly planets. Hence," & dGunModi(7) & " gunas have been included in total instead of normal " & dGunNrml(7) & " as per Salok:")
    ElseIf sBhakutParihar(3) = "Y" Then
        tt ("sBhakoot DOSH (Nav-Panchak) stand cancelled as Rashi of girl falls at 5th house when counted from Rashi of boy. Hence," & dGunModi(7) & " gunas have been included in total instead of normal " & dGunNrml(7) & " as per Salok:")
    ElseIf sBhakutParihar(4) = "Y" Then
        tt ("sBhakoot DOSH (Dvirdvadas) stand cancelled as Rashi of  girl  falls  at  12th  house when counted from Rashi of boy. Hence," & dGunModi(7) & " gunas have been included in total instead of normal " & dGunNrml(7) & " as per Salok:")
    End If

    'REMARKS OF GANA PARIHAR
    If sGanaParihar(1) = "Y" Then
        tt ("GANA DOSH stand cancelled due to RASHIS MAITRI/EKADHIPATYA.  Hence " & dGunModi(6) & " gunas have been included in total instead of " & dGunNrml(6) & ".")
    End If

    'REMARKS OF RASHISH MAITRI (Grah Maitri) PARIHAR
    If sRasisMatriParihar(1) = "Y" Then
        tt ("RASHISH MAITRI DOSH stand cancelled because sBhakoot is matching  to  its  maximum digit. Hence " & dGunModi(5) & " gunas are included in the total instead of usual " & dGunNrml(5) & " gunas.")
    End If

    'REMARKS OF YONI DOSH PARIHAR
    If sYoniParihar(1) = "Y" Then
        tt ("YONI DOSH has been cancelled because there is RASHISH MAITRI")
    End If

    'REMARKS OF TARA DOSH PARIHAR
    If sTaraParihar(1) = "Y" Then
        tt ("TARA DOSH has been cancelled because there is RASHISH MAITRI")
    End If

    'REMARKS OF VASAYA DOSH PARIHAR
    If sVasyaParihar(1) = "Y" Then
        tt ("VASYA DOSH has been cancelled because there is RASHISH MAITRI. & dGunModi(2) & " & " gunas have been included in total insted of " & dGunNrml(2) & ".")
    End If

    'REMARKS OF VARNA DOSH PARIHAR
    If sVarnaParihar(1) = "Y" Then
        tt ("VARNA DOSH has been cancelled because there is RASHISH MAITRI")
    End If

    tt (Replicate("=", iLnl))
    iLen = 45 - Len("REMEDIAL MEASURES") / 2
    tt (Space(iLen) & "REMEDIAL MEASURES")
    
    tt ("     Further, it is worth consideration as to which caste, native belongs to. If the boy belong to BRAHMIN, KSATRIYA, VAISYA or SOODRA caste  because NADI  Dosha is inauspicious for BRAHMINs, VARAN for KSATRIYAs, GANA for VAISAYAs and YONI for SOODRAs as per Salok:-")
    tt ("     NADI DOSASATU VIPRANAM VARNA DOSO ASATI BHOOBHUJAM")
    tt ("     VAISYANAM GANDOSAH SAYAT SOODRANAM YONI DOOSHANAM(Brihad Jyotish Sar P67)")
    tt ("     Though above cancellations are rigidly as per GRANTHA yet if there is any exception or difference of opinion, then remedies as suggested from GRANTHA can be followed:-")
    '-------------------------------------------------------------------------------------

    'Gun Upay
    If dGunNrml(1) = 0 Then tt ("For VARNA DOSH, donation of grains and cloth is advised")
    'IF dGunNrml(2) = 0 THEN Tx = Tx &chr(13) & "
    'IF dGunNrml(3) = 0 THEN Tx = Tx &chr(13) & "
    If dGunNrml(4) = 0 Then tt ("For TARA DOSH, donation of SENDHA NAMAK is advised")
    'IF dGunNrml(5) = 0 THEN Tx = Tx &chr(13) & "
    'IF dGunNrml(6) < 6 THEN Tx = Tx &chr(13) & "
    'IF dGunNrml(7) < 7 THEN Tx = Tx &chr(13) & "
    '-------------------------------------------------------------------------------------

    If dGunNrml(8) < 8 Then
        tt ("Donation of gold is advised for NADI fault as per Salok :-")
        tt ("DUSTE YOGE HEM CHANDRE SANKHA DHANY TITHARDHE TITHAU TANDULANSCH")
        tt ("VARE RATANAM BHE CHA GAAM HEM NADYAMDADYATSINDHU CHA TARASU RAHA")
        tt ("'Maha-Mrityunjaya Jap' is also a remedy for NADI DOSH")
    End If
    '-------------------------------------------------------------------------------------

    tt ("     Donation of gold is panacea for any type of GUNA DOSH as per Saloka:-")
    tt ("     GAVOANNAM VASANAM HEM SARVA DOSHAPHARKAM")
    '-------------------------------------------------------------------------------------

    'Manglik Upay
    If sManglik_Maitri = "Unsuitable" Or sManglik_Maitri = "Neutral (by cancellation of Dosha)" Then
        tt ("     If either of the candidate is having MANGLIK fault or any other  similar and strong negative YOGA then he should get married with PEEPAL  tree (or Oak plant), KUMBHA (water filled pot) or VISNU's statue before both the candidates are actually married.")
        tt ("   SALLAGNEACHYUTMOORTIPIPPALGHATAI KRITVA VIVAHAM SAFUTAM")
        tt ("   DADYATAM CHIRJEEVINEATAR NA BHADDOSHAH  PUNARBHOOBHAVAH")
    End If
    '=================================================================================

    tt (Replicate("=", iLnl))
    iLen = 45 - Len("FINAL REPORT") / 2
    tt (Space(iLen) & "FINAL REPORT")
    
    tt ("     Though this program is developed keeping in view the gist of knowledge from ancient ")
    tt ("Shastras  yet  Birth-Kundli  should  be judged personally  by a  seasoned astrologer for")
    tt ("accurate results. Computer program is an aid but we should remember that it is developed")
    tt ("by human beings and it can never replace human aspect i.e.")
    tt (" 1.Mangal should be judged alongwith other malefic planets with respect to Chalit-Chakra")
    tt (" 2.The 7th house and lord of 7th house should be considered carefully.")
    tt (" 3.Similarly, 5th, 2nd house and over fortune fortune should be matched.")
    tt ("Astrologer with pregmatic and real knowledge shall be able to give  proper advice.")
    tt ("DAMPATYOSCH MANO-ANAYO-ANYAM SOOKTISCH SHUBHADA VISESHATAH PROKTA")
    tt ("PANI-GRAHANAM     NRINAM     ATI-ARTHAM     CHINTNEEYAM     SAYAT (Prasna Marg,C23,S61,P428)")
    tt ("YASYAM  MANAS-SMASAKTAM  TAMEV  VIVAD  BUDHAH")
    tt ("SARVA-ANUGUNAY BHANGE-API MANO-ANUGUNTA-ADHIKA (Prasna Marg,C23,S62,P428)")
    tt ("Anyhow results as can be computerised, as much as possible, are as under:-")
    '-------------------------------------------------
    
    iSp = 20
    iLM = 5
    tt (Space(iLM) & Ql("GUN match", iSp) & Ql(sGun_Maitri, iSp) & Ql("MANGLIK match", iSp) & sManglik_Maitri)
    tt (Space(iLM) & Ql("DIN match", iSp) & Ql(sDin_Koot, iSp) & Ql("MAHENDRA match", iSp) & sMahendra_Maitri)
    tt (Space(iLM) & Ql("ISTRI-DEERAGH match", iSp) & Ql(sIstri_Deeragh, iSp) & Ql("RAJJU match", iSp) & sRajju_Maitri)
    tt (Space(iLM) & Ql("VARGA match", iSp) & Ql(sVrg_Maitri, iSp) & Ql("YUNJA match", iSp) & sYunja_Matri)
    tt (Space(iLM) & Ql("VIHAGA match", iSp) & Ql(sVihaga_Maitri, iSp) & Ql("HANSAK match", iSp) & sHansak_Matri)
    tt (Space(iLM) & Ql("GENDER match", iSp) & Ql(sGender, iSp) & Ql("NAKSATRA match", iSp) & sNak_Gotra)
    
End Sub

Private Sub Display_1stPage()
    '=================================================================================

    'DISPLAY OF 1ST PAGE Starts from here
    tt ("")
    tt (Space(35) & "ASATA KOOT MILAN")
    tt (Space(35) & "================")
    tt (Space(12) & "NAME OF MALE  : " & Ql(sNativeName_M, 20) & Space(10) & "NAME OF FEMALE  : " & Ql(sNativeName_F, 20))
    tt (Replicate("-", iLnl))
'        123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890
    tt ("NAME OF       MALE's     FEMALE's  MATCHING GUN   MATCHING GUN  TOTAL DOSHA    AREA OF")
    tt (" KOOT          KOOT        KOOT     (General)     (Considering   GUN present     LIFE ")
    tt ("                                                   cancellations)                     ")
    tt ("-------       ------     --------  ------------   -------------  ---  -----    -------")
   
Txt4 = ""
 
'@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
For Z = 1 To 8
    Txt = "": Txt1 = "": Txt2 = ""
     
    If Z > 1 Then Txt4 = Txt4 & Chr(13)
    
    Txt = Left(CStr(Choose(Z, "VARAN", "VASAYA", "TARA", "YONI", _
                         "RASHIS MAITRI", "GANA", "BHAKOOT", "NADI")) & Space(14), 14)

    Txt1 = Left(CStr(Choose(Z, sVaran_M, sVashya_M, sTaraName(iTaraNum_M), sYoni_M, _
                         sRashiPati_M, sGana_M, sBhakoot, sNadi_M)) & Space(11), 11)

    Txt2 = Left(CStr(Choose(Z, sVaran_F, sVashya_F, sTaraName(iTaraNum_F), sYoni_F, _
                         sRashiPati_F, sGana_F, sBhakoot, sNadi_F)) & Space(11), 11)

    Txt3 = Left(CStr(Choose(Z, "Work", "Dominance", "Destiny", "Mentality", "Compatibility", "Gun Level", "Love", "Health")) & Space(13), 13)
    
    sX = dGunNrml(Z)
    If InStr(sX, ".") > 0 Then
        sX = sX & Space(1)
    Else
        sX = sX & Space(3)
    End If
    
    sY = dGunModi(Z)
    
    If InStr(sY, ".") > 0 Then
        sY = sY & Space(1)
    Else
        sY = sY & Space(3)
    End If

    Txt4 = Txt4 & Txt & _
                  Txt1 & _
                  Txt2 & _
                  Qr(sX, 7) & _
                  Qr(sY, 15) & _
                  Qr(CStr(Z), 10) & _
                  Ql(Space(3) & sFault_Koot(Z), 10) & _
                  Txt3
Next Z
'@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@

    sX = CStr(dTot_Gun_Normal)
    If InStr(sX, ".") > 0 Then
        If Len(sX) = 3 Then
            sX = Space(1) & sX
        Else
            sX = sX & Space(1)
        End If
    Else
        sX = sX & Space(3)
    End If

    sY = CStr(dTotGunPariharYukt)
    If InStr(sY, ".") > 0 Then
         If Len(sY) = 3 Then
            sY = Space(1) & sY
        Else
             sY = sY & Space(1)
        End If
       
    Else
        sY = sY & Space(3)
    End If
    
    tt (Txt4)
    tt ("                         --------  ------------   -------------  ---                   ")
    tt ("                         GUN YOGA:" & Space(3) & Qr(sX, 6) & Space(9) & Qr(sY, 6) & Space(7) & "36")
    tt ("                         --------  ------------   -------------  ---                   ")
    'DISPLAY OF 1ST PAGE ENDS HERE
    '=================================================================================

End Sub

Private Function FindGunaString_FrVb6(ByVal iRow As Integer, iCol As Integer) As String
    'Reading data of Master-Matrix of GUNAS which have been copied from Martand-Jantri of 1984-85.
    
    'Open ".\MatchDet.Txt" For Input As #2
    'For iRow = 1 To 36
    '    For iCol = 1 To 36
    '    Input #2, sGun(iRow, iCol)   'Matching Gun
    '    If iRow_DataFile = iRow And iCol_DataFile = iCol Then Exit For
    '    Next iCol
    'Next iRow
    'Close #2
    
    sTxt = "Field" & iCol
    sSqlQuery = "Select " & sTxt & " from MatchDet where ID= " & iRow
    rsPlaceSub.Open sSqlQuery, conn, adOpenStatic, adLockReadOnly, adCmdText
    
    FindGunaString_FrVb6 = rsPlaceSub.Fields(sTxt) ' sGun(iRow_DataFile, iCol_DataFile)
End Function


Private Function FindGunaString_FrVbDotNet(ByVal iRow As Integer, iCol As Integer) As String
    'Reading data of Master-Matrix of GUNAS which have been copied from Martand-Jantri of 1984-85.
'        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
'
'        sConnectionstring.Open()
'        sDataAdapter = New OleDbDataAdapter("select * from MatchDet where ID =" & iRow, sConnectionstring)
'
'        sDataAdapter.Fill (iDataSet)
'
'        FindGunaString_FrVBdotNet = CStr(iDataSet.Tables(0).Rows(0)("Field" & CStr(iCol_DataFile)))
'        iDataSet.Clear()
'        sConnectionstring.Close()
'        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
End Function


Private Function Manglik_Grammar_N_Cancellation() As String
    'PURPOSE: Grammar and Candellation of Manglik Dosha
    'DEPENDENCY: Program "Manglik_Check(Mgl_Rsi_M, Lgn_Rsi_M)",
    '            "Manglik_Bhang_Vichar()" and
    '            "Manglik_Grammer"
    'Page level variables - dPltS_Male(1-9) of Boy and dPltS_Male of Girl

    'MANGLIK VICHAR OF BOY
    'Copied from Panchang-Divakar Jalandhar, Jantari:2007-08, Page158
    '& from other documents
    '----------------------------------------

    'In Male's Kundali, Manglik Yog forms or not.
    If iHsOfPlt_M(4) = 1 Or iHsOfPlt_M(4) = 4 Or _
       iHsOfPlt_M(4) = 7 Or iHsOfPlt_M(4) = 8 Or _
       iHsOfPlt_M(4) = 12 Then

        sLgnManglik_M = "Y"
    Else
        sLgnManglik_M = "N"
    End If
    '----------------------------------------

    'In Female's Kundali, Manglik Yog forms or not.
    If iHsOfPlt_F(4) = 1 Or iHsOfPlt_F(4) = 4 Or _
       iHsOfPlt_F(4) = 7 Or iHsOfPlt_F(4) = 8 Or _
       iHsOfPlt_F(4) = 12 Then

        sLgnManglik_F = "Y"
    Else
        sLgnManglik_F = "N"
    End If
    '--------------------------------------------------------------------------------------------------

    tt (Replicate("=", iLnl))
    Txt = "MANGLIK MATCHING"
    iLen = 45 - Len(Txt) / 2
    tt (Space(iLen) & Txt)

    If sLgnManglik_M = "Y" And sLgnManglik_F = "Y" Then
        'In case Boy & Girl, both are Manglik
        tt ("     Both the candidates (male as well as the female) are MANGLIK, hence  astrologically")
        tt ("matching is OK Manglikwise.")
        GoTo End_NoNeedToConsiderManglikBhang

    ElseIf sLgnManglik_M = "N" And sLgnManglik_F = "N" Then
        'In case Boy & Girl, both are Non-Manglik
        tt ("     Both the candidates (the male as well as the female)  are  NON-MANGLIK.  Therefore,")
        tt ("this match is quite suitable MANGLIKwise.")
        GoTo End_NoNeedToConsiderManglikBhang
    End If
    '--------------------------------
    
    
    'IF BOY IS MANGLIK BUT GIRL IS NOT
    If sLgnManglik_M = "Y" And sLgnManglik_F = "N" Then
        sNativeMF = "The boy"
        '----------------------------------------

        'Whether, in Girl's Kundali, Manglik Yog forms or not.
        If iHsOfPlt_M(4) = 1 Or iHsOfPlt_M(4) = 4 Or _
           iHsOfPlt_M(4) = 7 Or iHsOfPlt_M(4) = 8 Or _
           iHsOfPlt_M(4) = 12 Then

            sLgnManglik = "Y"
        Else
            sLgnManglik = "N"
        End If


        'Boy's Chander Manglik Yog forms or not.
        If iHsOfPltFrMoon_M(4) = 1 Or iHsOfPltFrMoon_M(4) = 4 Or _
           iHsOfPltFrMoon_M(4) = 7 Or iHsOfPltFrMoon_M(4) = 8 Or _
           iHsOfPltFrMoon_M(4) = 12 Then

            sChnManglik = "Y"
        Else
            sChnManglik = "N"
        End If

        'Boy's Parameters for Function Manglik_Bhang are prepared
        For Z = 1 To 10
            iRasi(Z) = iRasi_M(Z)
            iHsOfPlt(Z) = iHsOfPlt_M(Z)
                If Z <= 8 Then
                    iUA(Z) = iUA_M(Z)
                    iVM(Z) = iVM_M(Z)
                End If
        Next Z

        tt ("BOY's KUNDLI BEING DISCUSSED")

        Call Manglik_Bhang_Vichar

    End If
    '-----------------------------------------------------------------

    'IF GIRL IS MANGLIK BUT BOY IS NON-MANGLIK
    If sLgnManglik_M = "N" And sLgnManglik_F = "Y" Then
        sNativeMF = "The girl"
        '----------------------------------------

        'In Boy's Kundali, Chander Manglik Yog forms or not.
        If iHsOfPltFrMoon_M(4) = 1 Or iHsOfPltFrMoon_M(4) = 4 Or _
           iHsOfPltFrMoon_M(4) = 7 Or iHsOfPltFrMoon_M(4) = 8 Or _
           iHsOfPltFrMoon_M(4) = 12 Then

            sChnManglik = "Y"
        Else
            sChnManglik = "N"
        End If
        '----------------------------------------
        
        'Girl's Parameters for Function Manglik_Bhang are created
        For Z = 1 To 10
            iRasi(Z) = iRasi_F(Z)
            iHsOfPlt(Z) = iHsOfPlt_F(Z)
            If Z <= 8 Then
                iUA(Z) = iUA_F(Z)
                iVM(Z) = iVM_F(Z)
            End If
        Next Z

        tt ("GIRL's KUNDLI BEING DISCUSSED")

        Call Manglik_Bhang_Vichar
    End If
    '--------------------------------------
End_NoNeedToConsiderManglikBhang:
    
    If sLgnManglik_M = "Y" And sLgnManglik_F = "Y" Then
        sManglik_Maitri = "Suitable"
    ElseIf sLgnManglik_M = "N" And sLgnManglik_F = "N" Then
        sManglik_Maitri = "Suitable"
    ElseIf ManglikBhang = "YES" Then
        sManglik_Maitri = "Neutral (by cancellation of Dosha)"
    Else
        sManglik_Maitri = "Unsuitable"
    End If
    '---------------------------------------
    
    Manglik_Grammar_N_Cancellation = ""
End Function



Private Sub Manglik_Bhang_Vichar()

    Dim iChk As Integer
    Dim sNative As String, sSpouse As String
    iChk = 0
    
    If sNativeMF = "The boy" Then
        sSpouse = " the girl "
    Else
        sSpouse = " the boy "
    End If
    
    '1.
    If sChnManglik = "Y" Then
        tt ("     Though the " & sNativeMF & " is MANGLIK from lagan  KUNDLI  whereas  " & sSpouse & " is MANGLIK from")
        tt ("Chander KUNDLI, so this match is suitable as per SALOK :-")
        tt ("     UKATSTHANESU  CHANDRACH   GANYET   PAPKHECHRAN")
        tt ("     PAPADHIKAYE VARE SRESTHAM VIVAHAM PRAVDED BUDH (Brihad Jyotish Sar,P58)")

        iChk = iChk + 1
    End If

    '2.
    If (sRashish_Maitri = "YES" Or sRashish_Maitri_Nvms = "YES") And _
        sGana_M = sGana_F Then

        tt ("     Though " & sNativeMF & "  is MANGLIK and " & sSpouse & " is not manglik from lagan  KUNDLI,yet because")
        tt ("there is RASHISH-MAITRI & GANA-MAITRI this match is suitable as per below  noted SALOK:-")
        tt ("     RASHI MAITARAM YADAYATI GANAIKAYAM VA YADA BHAVET")
        tt ("     ATHVA   GUN   BAHULAYE   BHAUM  DOSHO  NA VIDYATE - Muhurta Deepak")

        iChk = iChk + 1
    End If

    '3.
    If dTot_Gun_Normal >= 30 Then
        tt ("     Though " & sNativeMF & "  is MANGLIK and " & sSpouse & " is not manglik from lagan KUNDLI, yet because")
        tt ("there is excellent matching of GUNAS this match is suitable as per below noted SALOK:-")
        tt ("     RASHI MAITAR YADAYATI GANAIKAYAM VA YADA BHAVET")
        tt ("     ATHVA   GUN   BAHULAYE  BHAUM DOSH NA VIDYATE")

        iChk = iChk + 1
    End If

    '4.
    Txt = ""
    'If Sun,Sat,Rah and/or Ket occupies 1, 4, 7, 8, 12th house
    For Z = 2 To 10
        If Z = 2 Or Z = 8 Or Z = 9 Or Z = 10 Then
            If iHsOfPlt(Z) = 1 Or iHsOfPlt(Z) = 4 Or iHsOfPlt(Z) = 7 Or _
               iHsOfPlt(Z) = 8 Or iHsOfPlt(Z) = 12 Then
                Txt = Txt & " " & CStr(Choose(Z, "", "Surya", "Chandrma", "Mangal", "Budh", "Guru", "Shukar", "Sani", "Rahu", "Ketu"))
            End If
        End If
    Next Z

    If Txt <> "" Then
        tt ("     Though  " & sNativeMF & "  is  MANGLIK  and  " & sSpouse & " is not manglik yet because PAPA GRAHAS " & Txt & _
            " is/are placed  either in 1st or 4th or 7th or 8th or 12th houses, this match is suitable as per " & _
            "SALOKAS:-")
        tt ("1.BHAUM TULYO YADA BHAUMO PAPO VA  TADRISHO  BHAVET")
        tt ("  VAR-VADHVORMITHASTATRA  BHAUM  DOSHO  NA  VIDYATE(Brihad Jyotish Sar,P58)")
        tt ("2.SANI BHAUMO ATHVA KASCHIT PAPO VA TADRISHO BHAVET")
        tt ("  TESHVEV   BHAVNESHVEV     BHAUMDOSH    VINASHKRIT - Phalit Sangrah, Anyeapi")
        tt ("3.BHAUMEN SADRISHO BHAUMAH PAPO VA TADRISHO BHAVET, VIVAHA SHUBHADAH PROKATSCHIRAYU PUTRAPAUTRADAH")
        tt ("4.YAMITRE CH SADA SAURI LAGNE VA HIBUKE TATHA, ASHTAME DVADSHO CHAIV BHAUMDOSHO NA VIDYATE")

        iChk = iChk + 1
    End If

    '5.
    If iHsOfPlt(4) = 1 And iRasi(1) = 1 Then
        tt ("     Though, roughly, " & sNativeMF & "'s kundali is MANGLIK from lagan KUNDALI yet, due to")
        tt ("Mangal is occupying 1st house and is placed in Mesh Rasi, therefore,  Manglik  yoga  has")
        tt ("been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE")
        tt ("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE")

        iChk = iChk + 1
    End If

    '6.
    If iHsOfPlt(4) = 4 And iRasi(4) = 8 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is MANGLIK from lagan KUNDLI yet, due to")
        tt ("Mangal is occupying 4th house and is placed in VRISCHIKA Rasi,therefore,Manglik yoga has")
        tt ("been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE")
        tt ("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE")

        iChk = iChk + 1
    End If

    '7.
    If iHsOfPlt(4) = 7 And iRasi(4) = 2 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is MANGLIK from lagan KUNDLI yet, due  to")
        tt ("Mangal is occupying 7th house and is placed in  VRISH  Rasi, therefore, Manglik yoga has")
        tt ("been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE")
        tt ("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE")

        iChk = iChk + 1
    End If

    '8.
    If iHsOfPlt(4) = 7 And iRasi(4) = 10 Then
        tt ("     Though, roughly," & sNativeMF & "'s KUNDLI is MANGLIK from lagan KUNDLI  yet, due  to")
        tt ("Mangal is occupying 7th house and is placed in MAKAR Rasi, therefore,  Manglik  yoga has")
        tt ("been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE   CHAPE   PATALE  VRISCHIKE KUJE")
        tt ("     DYOONE MRIGE KARKI CHA ASTAU BHAUM DOSH NA VIDYATE - Muhu.Parijat")

        iChk = iChk + 1
    End If

    '9.
    If iHsOfPlt(4) = 8 And iRasi(4) = 11 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is MANGLIK from lagan KUNDLI yet,  due  to")
        tt ("Mangal is occupying 8th house and is placed in KUMBH  Rasi, therefore, Manglik  yoga has")
        tt ("been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE")
        tt ("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE")

        iChk = iChk + 1
    End If

    '10.
    If iHsOfPlt(4) = 8 And iRasi(4) = 4 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is MANGLIK from  lagan  KUNDLI yet, due to")
        tt ("Mangal is occupying 8th house and is placed in NEECH Rasi, therefore, Manglik  yoga  has")
        tt ("been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE  CHAPE  PATALE VRISCHIKE KUJE")
        tt ("     DYOONE MRIGE KARKICHASTAU BHAUM DOSH NA VIDYATE")

        iChk = iChk + 1
    End If

    '11.
    If iHsOfPlt(4) = 12 And iRasi(4) = 9 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is MANGLIK from lagan  KUNDLI yet, due  to")
        tt ("been Mangal is occupying 12th house and is placed in DHANU Rasi, therefore, Manglik yoga")
        tt ("has been cancelled as per Saloka :-")
        tt ("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE")
        tt ("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE")

        iChk = iChk + 1
    End If

    '12.
    If iHsOfPlt(4) = 8 And (iRasi(4) = 3 Or iRasi(4) = 6) Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is MANGLIK from lagan  KUNDLI yet, due to")
        tt ("Mangal is occupying 8th house and is placed in SATRU Rasi, therefore, Manglik  yoga  has")
        tt ("been cancelled as per Saloka :-")
        tt ("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA")
        tt ("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE")

        iChk = iChk + 1
    End If

    '13.
    iX = iFNR(iHsOfPlt(4) - iHsOfPlt(6), 12) + 1
    If iX = 5 Or iX = 7 Or iX = 9 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan  KUNDLI yet as Mangal")
        tt ("is aspected by Guru (with full aspect), Manglik yoga has been cancelled as per Saloka :-")
        tt ("     NA MANGALI CHANDER BHRIGU DVITEEYE,NA MANGALI PASYATI YASYA JEEVAH")
        tt ("     NA  MANGALI KENDERGATE  CHA  RAHUH, NA MANGALI  MANGAL  RAHU  YOGE - Muhurta Deepak")

        iChk = iChk + 1
    End If

    '14.
    If iHsOfPlt(4) = iHsOfPlt(9) Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI  is  Manglik from Lagan  KUNDLI  yet")
        tt ("because  Mangal is conjoined with Rahu, Manglik Yoga has been cancelled as per Saloka :-")
        tt ("     NA MANGALI CHANDER BHRIGU DVITEEYE,NA MANGALI PASYATI YASYA JEEVAH")
        tt ("     NA  MANGALI KENDERGATE  CHA  RAHUH, NA MANGALI  MANGAL  RAHU  YOGE - Muhurta Deepak")

        iChk = iChk + 1
    End If

    '15.
    If iHsOfPlt(3) = 2 And iHsOfPlt(7) = 2 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan KUNDLI yet because there is")
        tt ("conjunction of Chander and Shukar in 2nd house therefore, Manglik  Yoga  has  been cancelled as")
        tt ("per Saloka :-")
        tt ("     NA MANGALI CHANDER BHRIGU DVITEEYE,NA MANGALI PASYATI YASYA JEEVAH")
        tt ("     NA  MANGALI KENDERGATE  CHA  RAHUH, NA MANGALI  MANGAL  RAHU  YOGE - Muhurta Deepak")

        iChk = iChk + 1
    End If

    '16.
    If iRasi(6) = 10 Or iRasi(6) = 2 Or iRasi(6) = 7 Or iRasi(6) = 3 Or iRasi(6) = 6 Then
        'Do nothing if Jup in Enemy sign.
    Else
        If iHsOfPlt(6) = 1 Or iHsOfPlt(6) = 7 Then
            tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan KUNDLI yet because)")
            tt ("strong Guru (not placed in Neech/enemical Rasi) is occupying 1st/7th  house, Mangalik yoga")
            tt ("has been cancelled as per Saloka :-")
            tt ("     SABLE  GURAO BHRIGAO VA LAGNE DYOONE ATHVA BHAUME")
            tt ("     VAKRE NEECH ARI GRIHE VA  ASTE  API NA KUJ DOSHAH - Muhurta Deepak")

            iChk = iChk + 1
        End If
    End If

    '17.
    If iHsOfPlt(7) = 6 Or iHsOfPlt(7) = 4 Or iHsOfPlt(7) = 5 Then
        'Do nothing if Shukar in Shatru Rashi.
    Else
        If iHsOfPlt(7) = 1 Or iHsOfPlt(7) = 7 Then
            tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan KUNDLI yet")
            tt ("because  strong  Shukar (not placed in Neech/enemical Rasi) is occupying 1st/7th house,")
            tt (" Mangalik yoga has been cancelled as per Saloka :-")
            tt ("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA")
            tt ("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE")

            iChk = iChk + 1
        End If
    End If

    '18.
    If (iHsOfPlt(2) = 3 Or iHsOfPlt(2) = 6 Or iHsOfPlt(2) = 11) And _
       (iHsOfPlt(8) = 3 Or iHsOfPlt(8) = 6 Or iHsOfPlt(8) = 11) And _
       (iHsOfPlt(9) = 3 Or iHsOfPlt(9) = 6 Or iHsOfPlt(9) = 11) Then

        If (iHsOfPlt(3) = 1 Or iHsOfPlt(3) = 4 Or iHsOfPlt(3) = 7 Or iHsOfPlt(3) = 10 Or iHsOfPlt(3) = 5 Or iHsOfPlt(3) = 9) And _
           (iHsOfPlt(5) = 1 Or iHsOfPlt(5) = 4 Or iHsOfPlt(5) = 7 Or iHsOfPlt(5) = 10 Or iHsOfPlt(5) = 5 Or iHsOfPlt(5) = 9) And _
           (iHsOfPlt(6) = 1 Or iHsOfPlt(6) = 4 Or iHsOfPlt(6) = 7 Or iHsOfPlt(6) = 10 Or iHsOfPlt(6) = 5 Or iHsOfPlt(6) = 9) And _
           (iHsOfPlt(7) = 1 Or iHsOfPlt(7) = 4 Or iHsOfPlt(7) = 7 Or iHsOfPlt(7) = 10 Or iHsOfPlt(7) = 5 Or iHsOfPlt(7) = 9) Then

            tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan KUNDLI yet because")
            tt ("Shubh Grahas are occupying KENDER/TRIKONAS where PAPIS  are  occupying 3rd/6th/11th house of")
            tt ("the KUNDLI, so, Manglik Yoga yoga has been cancelled as per Saloka :- ")
            tt ("     KENDER KONE SHUBHADAYE CHA TRISADAYE APYASADGRAHA")
            tt ("     TATHA   BHAUMASYA  DOSHO  NA MADANE  MADAPASTATHA")

            iChk = iChk + 1
        End If
    End If

    '19.
    If iVM(4) = 1 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan KUNDLI yet because")
        tt ("Mangal is VAKRI, Manglik Yoga has been cancelled as per Saloka :-")
        tt ("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA")
        tt ("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE")

        iChk = iChk + 1
    End If

    '20.
    If iUA(4) = 1 Then
        tt ("     Though, roughly, " & sNativeMF & "'s KUNDLI is Manglik from Lagan KUNDLI yet because")
        tt ("Mangal is ASTHA, Manglik Yoga has been cancelled as per Saloka:-")
        tt ("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA")
        tt ("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE")

        iChk = iChk + 1
    End If
    '----------------------------------------

    'Manglik Bhang ho raha hai ya nahin.
    If iChk = 0 Then
        tt ("     " & sNativeMF & "  is Manglik but " & sSpouse & " is not Manglik. However, remedies as suggested from Granthas can be followed.")
    Else
        ManglikBhang = "YES"
    End If
End Sub


Private Function Rashish_Matri(ByVal iBoyRsi As Integer, ByVal iGirlRsi As Integer) As String
    If (iBoyRsi = 1 Or iBoyRsi = 8 Or iBoyRsi = 5 Or iBoyRsi = 9 _
        Or iBoyRsi = 12) _
       And (iGirlRsi = 1 Or iGirlRsi = 4 Or iGirlRsi = 5 Or iGirlRsi = 8 Or iGirlRsi = 9 Or iGirlRsi = 12) Then
        Txt = "YES"
    ElseIf (iBoyRsi = 2 Or iBoyRsi = 7 Or iBoyRsi = 10 Or iBoyRsi = 11) And (iGirlRsi = 2 Or iGirlRsi = 3 Or iGirlRsi = 6 Or iGirlRsi = 7 Or iGirlRsi = 10 Or iGirlRsi = 11) Then
        Txt = "YES"
    ElseIf (iBoyRsi = 3 Or iBoyRsi = 6) And (iGirlRsi = 2 Or iGirlRsi = 3 Or iGirlRsi = 5 Or iGirlRsi = 6 Or iGirlRsi = 7 Or iGirlRsi = 10 Or iGirlRsi = 11) Then
        Txt = "YES"
    ElseIf (iBoyRsi = 4) And (iGirlRsi = 3 Or iGirlRsi = 4 Or iGirlRsi = 6) Then
        Txt = "YES"
    Else
        Txt = "NO"
    End If
    Rashish_Matri = Txt
End Function


Private Sub Varaga_Vichar()

    'VARGA VICHAR
    Dim iVrgMatri As Integer, iVrg_Male As Integer, iVrg_Female As Integer, iY As Integer

    tt ("(1)  VARGA MATCH")

    'Varag-Name converted into Varag-Number and
    'checked whether Boy's Varag  falls at 4th (friendly) place when
    'counted from Girl's Varag Or falls at 5th (inimical) place

    Txt = "1GARUDA 2MARJAR 3SIMHA 4SWAN 5SARPA 6MUSAK 7MRIG 8MENDHA"
    
    iVrg_Female = Mid(Txt, InStr(Txt, sVargaName_F) - 1, 1)
    iVrg_Male = Mid(Txt, InStr(Txt, sVargaName_M) - 1, 1)

    iVrgMatri = iX - iY

    If iVrgMatri < 1 Then
        iVrgMatri = iVrgMatri + 8
    End If
    '------------------------------------

    If iVrgMatri = 3 Then
        sVrg_Maitri = "Suitable"

        tt ("     VARGA of both the candidates is friendly  towards  each  other  hence,  matching is")
        tt ("suitable VARGAwise. Varga of male is " & sVargaName_M & " & of female is " & sVargaName_F)
    ElseIf iVrgMatri = 4 And sRashish_Maitri = "YES" Then
        sVrg_Maitri = "Neutral (by cancellation of Dosha)"
        tt ("     VARGA of both of candidates is though enemical  towards  each  other yet due to the")
        tt ("fact that there is RASHIS MAITRI in this case,VARGA DOSH stand cancelled and is suitable")
        tt ("VARGAWISE. Varga of male is " & sVargaName_M & " & of female is " & sVargaName_F)
    ElseIf iVrgMatri = 4 And sRashish_Maitri = "NO" Then
        sVrg_Maitri = "Unsuitable"
        tt ("     VARGA of both the candidates is enemical towards each other hence,  VARGA matching")
        tt ("is lacking in this compatibility. Varga of male is " & sVargaName_M & " & of female is " & sVargaName_F)
    ElseIf iVrgMatri <> 3 Or iVrgMatri <> 4 Then
        sVrg_Maitri = "Neutral"
        tt ("     VARGA of both the candidates is neutral towards each other hence,normal matching is")
        tt ("suitable VARGAWISE. Varga of male is " & sVargaName_M & " & of female is " & sVargaName_F)
    End If
    '------------------------------------
    tt ("(Muhurta Chintamani, Page-354)")
    
End Sub


Private Sub Yunja_Vichar()
    'YUNJA VICHAR
    tt ("(2)  YUNJA MATCH")

    If sYunja_M = "POORVA" And sYunja_F = "POORVA" Then
        tt ("     YUNJA of both the  candidates is 'PURVA'. Hence female's love towards male is noted")
        tt ("to be much. ")
        sYunja_Matri = "Suitable"
    ElseIf sYunja_M = "MADHYA" And sYunja_F = "MADHYA" Then
        tt ("     YUNJA of both the candidates is 'MADHYA'.Hence much love between the two candidates")
        tt ("is indicated")
        sYunja_Matri = "Suitable"
    ElseIf sYunja_M = "ANTYA" And sYunja_F = "ANTYA" Then
        tt ("     YUNJA of both the candidates is 'ANTYA'. Hence much love towards female by the male")
        tt ("is expressed.")
        sYunja_Matri = "Suitable"
    ElseIf sYunja_M = "ANTYA" And sYunja_F = "POORVA" Then
        'Muhurat Ganpati, Vivah Parakaran, Salok 14-15, Page 138. There word 'Punji Preeti' is written for Yunja
        'This condition is unavailable in Muhurta Chintamani. So, current subroutine closed by 'Exit Sub'
        tt ("     YUNJA of male is 'ANTYA' and 'POORVA' of female. Hence male will be liked/loved by female")
        sYunja_Matri = "Suitable"
        tt ("(Muhurta Ganpati,Vivah Parakaran, Salok 14-15, Page 138)")
        Exit Sub
    ElseIf (sYunja_M <> sYunja_F) And (sRashish_Maitri_Nvms = "YES" Or sRashish_Maitri = "YES") Then
        tt ("     YUNJA of boy and  girl is  though  not matching yet there is RASHISH MAITRI in this")
        tt ("compatibility.  So, YUNJA DOSH has been cancelled.")
        sYunja_Matri = "Neutral (by cancellation of Dosha)"
    ElseIf sYunja_M <> sYunja_F Then
        tt ("     YUNJA of both the candidates is  not  matching.  Hence,  average love  between  them is")
        tt ("indicated.")
        sYunja_Matri = "Unsuitable"
    End If
    
    tt ("(Muhurta Chintamani, Page-353)")

End Sub


Private Sub Hansak_Vichar()
    ' HANSAK VICHAR (TATVA MAITRI)

    tt ("(3)  HANSAK MATCH")

    'Hansak_Same:
    If (sHansak_M = "AGANI" And sHansak_F = "AGANI") Or _
       (sHansak_M = "VAYU" And sHansak_F = "VAYU") Or _
       (sHansak_M = "PRITHAVI" And sHansak_F = "PRITHAVI") Or _
       (sHansak_M = "JALA" And sHansak_F = "JALA") Then

        tt ("     HANSAK  of  male  and  female  are  the  same,  friendly relation between them")
        tt ("is indicated. Element of male is " & sHansak_M & " & of female is " & sHansak_F)
        sHansak_Matri = "Suitable"

        'Hansak_Friend:
    ElseIf (sHansak_M = "VAYU" And sHansak_F = "JALA") Or _
           (sHansak_M = "AGANI" And sHansak_F = "PRITHAVI") Or _
           (sHansak_M = "JALA" And sHansak_F = "VAYU") Or _
           (sHansak_M = "PRITHAVI" And sHansak_F = "JALA") Then

        tt ("     HANSAK of male and female are mutually friends, friendly relation  between them")
        tt ("is indicated. Element of male is " & sHansak_M & " & of female is " & sHansak_F)
        sHansak_Matri = "Suitable"
        'Hansak_Great_Friend:
    ElseIf (sHansak_M = "VAYU" And sHansak_F = "AGANI") Or _
        (sHansak_M = "AGANI" And sHansak_F = "VAYU") Or _
        (sHansak_M = "JALA" And sHansak_F = "PRITHAVI") Or _
        (sHansak_M = "PRITHAVI" And sHansak_F = "AGANI") Then

        tt ("     HANSAK of  male and female are mutually great griends, great friendship between")
        tt ("them is indicated. Element of male is " & sHansak_M & " & of female is " & sHansak_F)
        sHansak_Matri = "Yes, good matching"
        'Hansak_Cancel_Enemy:
    ElseIf ((sHansak_M = "PRITHAVI" And sHansak_F = "VAYU") Or _
            (sHansak_M = "AGANI" And sHansak_F = "JALA") Or _
            (sHansak_M = "JALA" And sHansak_F = "AGANI") Or _
            (sHansak_M = "VAYU" And sHansak_F = "PRITHAVI")) _
        And (sRashish_Maitri_Nvms = "YES" Or sRashish_Maitri = "YES") Then

        tt ("     Though HANSAKs of male and female are mutually enemies,yet because there is RASHISH")
        tt ("MAITRI, matching is normal Elementwise. Boy is " & sHansak_M & " & of girl is " & sHansak_F)
        sHansak_Matri = "Neutral (by cancellation of Dosha)"
    Else
        'Hansak_Enemy:
        tt ("     HANSAK of male and female are mutually enemies and there is  no  RASHISH MAITRI")
        tt ("(for its cancellation), match is not so suitable")
        tt ("Elementwise. Element of male is " & sHansak_M & " & of female is " & sHansak_F)
        sHansak_Matri = "Unsuitable"
    End If
    'Tx = Tx &chr(13) & "??? (Reference for Hansak?)"
End Sub


Private Sub Rashi_Match()
    Dim iDiff As Integer

    'HARMONY_OF_MUTUAL_RASHIs = "Unsuitable"
    'Tx = Tx &chr(13) & "(4)  HARMONY OF MUTUAL RASHIs (GRANTH:PRASNA-MARG)"
    '-----------------------------------------------------------------------

    sSaloka = "     JANAMRIKSTO DVITRIVEDVAANANGRASHIJO VARJYA" & Chr(13) & _
              "     GRAHYOVRAH BHINNA NAKSATARA CHA AIK RASHIJ (Prasna Marg, C21, S3)"

    iDiff = iFNR(iRasiNum_M - iRasiNum_F, 12) + 1

    '1.Var-Vadhu ki Rashi ka Samanjasya
    '(a) If boy's Rashi are born in the same Rashi (falls 1st from Rashi of boy) and
    'Nakshatras of boy and girl are different from each other, Marriage is auspicious.
    '(Prashna Marg, Chapter-21, Saloka-3, Page-411)

    '(b) If boy's Rashi falls 2nd, 3rd, 4th, 5th or 6th (2nd to 6th) from Rashi of boy then
    'marriage is prohibited with that boy (Prashna Marg, Chapter-21, Saloka-3, Page-411)
    If iDiff = 2 Then
        tt ("     As boy's Rashi falls 2nd from the girl, loss of money is indicated.")
        tt (sSaloka)
    ElseIf iDiff = 3 Then
        tt ("     As boy's Rashi falls 3rd from the girl, grief is indicated.")
        tt (sSaloka)
    ElseIf iDiff = 4 Then
        tt ("     As boy's Rashi falls 4th from the girl, mutual opposition is indicated.")
        tt (sSaloka)
    ElseIf iDiff = 5 Then
        tt ("     As boy's Rashi falls 5th from the girl, loss of son is indicated.")
        tt (sSaloka)
    ElseIf iDiff = 6 Then
        tt ("     As boy's Rashi falls 6th from the girl, addiction, diseases, misfortune (VIPATTI)")
        tt ("is indicated.")
        tt (sSaloka)
    ElseIf iDiff = 1 Then
        tt ("     As Rashis are boy & girl are the same but Nakshatras are different from each other,")
        tt ("match is suitable, this way.")
        tt (sSaloka)
    Else
        tt ("     As boy's Rashi falls 7th to 12th from the girl, this match is suitable, this way.")
        tt (sSaloka)
        HARMONY_OF_MUTUAL_RASHIs = "Suitable"
    End If
End Sub


Private Sub Din_Vichar()
    'DIN KOOT (SR.NO. 1 OUT OF 10 KOOTS), Prashan-Marg, Adhyaya-21, Saloka19, Page-417
    'Var ke Janam Nakshatar se aage panchvan, dasvan aur beesvan Nakshatar Kanya ka ho to ashubh hai.

    Dim iKanya_se_Var_Ka_Nak As Integer

    tt ("(5)  DIN KOOT : Luck and better health of bride and bridegroom for long Number of years.")
    tt (" More important this Match is for Brahmins. (Prasna Marg, C21, KS Krishnamurti, Page-16)")

    iKanya_se_Var_Ka_Nak = iNakNum_F - iNakNum_M + 1
    If iKanya_se_Var_Ka_Nak < 1 Then iKanya_se_Var_Ka_Nak = (iKanya_se_Var_Ka_Nak + 27)

    If iKanya_se_Var_Ka_Nak = 5 Or iKanya_se_Var_Ka_Nak = 10 Or iKanya_se_Var_Ka_Nak = 20 Then
        tt ("     There is positive influence caused by the Nakshatra Number of the girl being " & iKanya_se_Var_Ka_Nak)
        tt ("from that of the boy.")
        sDin_Koot = "Suitable"
    Else
        tt ("     There is negative influence caused by the Nakshatra Number of the girl being " & iKanya_se_Var_Ka_Nak)
        tt ("from that of the boy.")
        sDin_Koot = "Unsuitable"
    End If

End Sub


Private Sub Mahender_Vichar()
    'MAHENDER VICHAR  Page-418 KOOT (SR.NO. 3 OUT OF 10 KOOTS)
    'Kanya ke janam nakshatar se purush ka nakshatar yadi 4,7,10 ho to Shubh Phaldayak,
    'Istri ke janam nakshatar se purush ka nakshatar adhik door hona Shubh Phaldayak hota hai
    Dim iDiff As Integer
    sSaloka = "     MAHENDEROABADHYADRIDIKTARAH    KANYA    JANAMRIKACH   BHAH" & Chr(13) & _
              "     ISTRI JANAMTO ATI DOOR-RASTHAM PUNJANAMRIKSHAM SHUBHAVAHAM(Prasna Marg,C23,S3,P418)"
    tt (sSaloka)
    tt ("(6)  'MAHENDRA-UPENDRA' KOOT : If this matching is suitable among the couple,it indicates")
    tt ("that they will have children/grand-children.  Attachment & general well-being is assured.")

    sMahendra_Maitri = "Suitable"

    iDiff = iFNR(iNakNum_M - iNakNum_F, 27) + 1

    If iDiff = 4 Then
        tt ("     As boy's Nakshatra falls 4th from the girl's, this  yoga  called 'MAHENDER' is")
        tt (" auspicious for wealth and grains.")
        tt (sSaloka)
    ElseIf iDiff = 7 Then
        tt ("     As boy's Nakshatra falls 7th from girl's nakshatra, this  yoga  called 'UPENDER' is")
        tt (" auspicious for children.")
        tt (sSaloka)
    ElseIf iDiff = 10 Then
        tt ("     As boy's Nakshatra falls 10th from girl's  nakshatra,  this  match  is  auspicious.")
        tt (sSaloka)
    ElseIf (iDiff < 4 Or iDiff > 24) And (iDiff <> 4 Or iDiff <> 7 Or iDiff <> 10) Then
        tt ("     As boy's Nakshatra falls very near to the girl nakshatra, mutual opposition is indicated.")
        tt (sSaloka)
        sMahendra_Maitri = "Unsuitable"
    Else
        tt ("     As boy's Nakshatra does not fall very near to the girl nakshatra, mutual attraction")
        tt ("is indicated.")
        tt (sSaloka)
    End If

End Sub


Private Sub Istri_Deergha_Vichar()
    'ISTRI-DEERGHA KOOT (SR.NO. 4 OUT OF 10 KOOTS), Prashan-Marg, Adhyaya-21, Saloka26, Page-418
    'Kanya Ke Nakshatar se Var ke Nakshatar tak ginane par Sankhya 15 se adhik ho to Istri-Deeragh Yog hoga.

    Dim iVar_se_Kanya_Ka_Nak As Integer

    tt ("(7)  ISTRI-DEERGHA KOOT : When this koot is suitable, couple can enjoy all the fruits of")
    tt ("life in this world.  Thus, general welfare is assured.")

    iVar_se_Kanya_Ka_Nak = iNakNum_F - iNakNum_M + 1
    If iVar_se_Kanya_Ka_Nak < 1 Then iVar_se_Kanya_Ka_Nak = (iVar_se_Kanya_Ka_Nak + 27)

    If iVar_se_Kanya_Ka_Nak > 15 Then
        tt ("     As boy's Nakshatra is beyond the 15th Nakshatra from that of the girl, welfare will")
        tt ("be in the marriage.")
        sIstri_Deeragh = "Suitable"
    Else
        tt ("     The Nakshatra of the boy is not beyond the 15th Nakshatra from that of the girl,")
        tt ("causing incompatibility in this regard.  Less welfare will be in the marriage.")
        sIstri_Deeragh = "Unsuitable"
    End If
End Sub


Private Sub Vedha_Vichar()
    Dim Vedh_Match As String

    'VEDH-KOOT(SR.NO. 10 OUT OF 10 KOOTS), Prashan-Marg, Adhyaya-21/Page-611 Vivek's-book
    'Marriage Married Life & Children' by Krishnamurthy, Page-41
    'Ed ka nakshatar phalan ho aur doosre ka nakshatar phalan nahin hona chahiye.
    'Krishnamurthy writes in excess of Prashan-Marg Ashwini- Jyestha & Kritika. I followed P-Marg.

    tt ("(8)  VEDH-KOOT : If there is no Vedha, there will be no evil effects in married life.They")
    tt ("will not feel sorry for having had such match. (KS Krishnamurti, P18)")

    If (sNakshatarName_M = "ASHWINI" And sNakshatarName_F = "JYESTHA") Or _
       (sNakshatarName_M = "BHARANI" And sNakshatarName_F = "PUSHYA") Or _
       (sNakshatarName_M = "KRITIKA" And sNakshatarName_F = "VISAKHA") Or _
       (sNakshatarName_M = "ROHINI" And sNakshatarName_F = "SWATI") Or _
       (sNakshatarName_M = "ANURADHA" And sNakshatarName_F = "SHARAWAN") Or _
       (sNakshatarName_M = "PUNARVASU" And sNakshatarName_F = "U.SHADA") Or _
       (sNakshatarName_M = "PUSHYA" And sNakshatarName_F = "P.SHADA") Or _
       (sNakshatarName_M = "ASHLESHA" And sNakshatarName_F = "MOOLA") Or _
       (sNakshatarName_M = "MAGHA" And sNakshatarName_F = "REVATI") Or _
       (sNakshatarName_M = "MRIGSHIRA" And sNakshatarName_F = "CHITRA") Or _
       (sNakshatarName_F = "ASHWINI" And sNakshatarName_M = "JYESTHA") Or _
       (sNakshatarName_F = "BHARANI" And sNakshatarName_M = "PUSHYA") Or _
       (sNakshatarName_F = "KRITIKA" And sNakshatarName_M = "VISAKHA") Or _
       (sNakshatarName_F = "ROHINI" And sNakshatarName_M = "SWATI") Or _
       (sNakshatarName_F = "ANURADHA" And sNakshatarName_M = "SHARAWAN") Or _
       (sNakshatarName_F = "PUNARVASU" And sNakshatarName_M = "U.SHADA") Or _
       (sNakshatarName_F = "PUSHYA" And sNakshatarName_M = "P.SHADA") Or _
       (sNakshatarName_F = "ASHLESHA" And sNakshatarName_M = "MOOLA") Or _
       (sNakshatarName_F = "MAGHA" And sNakshatarName_M = "REVATI") Or _
       (sNakshatarName_F = "MRIGSHIRA" And sNakshatarName_M = "CHITRA") Then

        tt ("     The Nakshatras of the couple are not repellent.  There is compatibility in this")
        tt ("regard conferring upon the couple with many children. ")
        Vedh_Match = "Suitable"
    Else
        tt ("     The Nakshatras of the couple are repellent.  There is less compatibility in this")
        tt ("regard. It may affect the progeny.")
        Vedh_Match = "Unsuitable"
    End If
End Sub


Private Sub Vihag_Vichar()
    'VIHAG VICHAR  Page-422

    Dim sSaloka As String

    sSaloka = "     BHARANDAKAH   PANGALKAAKTAMARCHOOD   SHIKHANDITI   KHAGAH  KRAMEN" & Chr(13) & _
              "     VAANANGTARKESVISHU SANKHYA BHANAM SHRESHATHAM TAYOREK VIHANGAMTVAM(Prasna Marg,C23,39,P422)"

    tt ("(9)  'VIHAGA' CONSIDERATION")

    sVihaga_Maitri = "Suitable"

    If (iNakNum_M <= 5 And iNakNum_F <= 5) Then
        tt ("     As Nakshatras of boy and girl are represented by bird 'BHARANDAK', so this match is")
        tt ("auspicious.")
    ElseIf (iNakNum_M >= 6 And iNakNum_M <= 11) And (iNakNum_F >= 6 And iNakNum_F <= 11) Then
        tt ("     As Nakshatras of boy and girl are represented by bird 'PINGAL', so this match is")
        tt ("auspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 12 And iNakNum_M <= 17) And (iNakNum_F >= 12 And iNakNum_F <= 17) Then
        tt ("     As Nakshatras of boy and girl are represented by bird 'KAAK', so this match is")
        tt ("auspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 18 And iNakNum_M <= 22) And (iNakNum_F >= 18 And iNakNum_F <= 22) Then
        tt ("     As Nakshatras of boy and girl are represented by bird 'TAMARCHOOD', so this match is")
        tt ("auspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 23 And iNakNum_M <= 27) And (iNakNum_F >= 22 And iNakNum_F <= 27) Then
        tt ("     As Nakshatras of boy and girl are represented by bird 'SHIKHANDI', so this match is")
        tt ("auspicious.")
        tt (sSaloka)
    Else
        tt ("     As VIHAGs of boy and girl are not the same, hence normal compatibility is indicated ")
        sVihaga_Maitri = "Neutral"
        tt (sSaloka)
    End If
End Sub


Private Sub Istri_Purush_Vichar()
    'GENDER (ISTRI-PURUSH) MATCH, 'MARRIAGE MARRIED LIFE & CHILDREN' BY KRISHNAMUTRY, PAGE 42-43
    'Var ka Nakshatar Purush aur Kanya ka Nakshatar Istri hona chahiye.
    'Var aur Kanya men se kisi ek ka Nakshatar Napunsak ho aur Doosre ka Istri ya Purush ho to Uchit hoga.
    'Donon ed saman hon to 'FAIR' kaha jayega.
    'Donon Napunsak hon to Granth Chup hai. 'NEUTRAL' kaha jayega.

    Dim X As Integer, Y As Integer
    Dim sNak_M_sGender As String, sNak_F_sGender As String

    tt ("(10) GENDER MATCH OF NAKSHATRA")
    sGender = "Unsuitable"

    X = iNakNum_M
    Y = iNakNum_F

    If X = 1 Or X = 3 Or X = 4 Or X = 7 Or X = 8 Or X = 13 Or X = 17 Or X = 25 Or X = 26 Or X = 27 Then
        sNak_M_sGender = "MALE"
    ElseIf X = 5 Or X = 19 Or X = 24 Then
        sNak_M_sGender = "ENUCH"
    Else
        sNak_M_sGender = "FEMALE"
    End If

    If Y = 1 Or Y = 3 Or Y = 4 Or Y = 7 Or Y = 8 Or Y = 13 Or Y = 17 Or Y = 25 Or Y = 26 Or Y = 27 Then
        sNak_F_sGender = "MALE"
    ElseIf Y = 5 Or Y = 19 Or Y = 24 Then
        sNak_F_sGender = "ENUCH"
    Else
        sNak_F_sGender = "FEMALE"
    End If
    '-------------
    If sNak_M_sGender = "MALE" And sNak_F_sGender = "MALE" Then
        tt ("     sGender of Nakshatras relating to both (boy and girl) are same 'MALE'. Hence, good")
        tt ("matching is indicated.")
        sGender = "Suitable"
    ElseIf sNak_M_sGender = "MALE" And sNak_F_sGender = "FEMALE" Then
        tt ("     sGender of boy's Nakshatra is 'MALE' and that of girl's is 'FEMALE'. Therefore, good")
        tt ("matching is indicated.")
        sGender = "Suitable"
    ElseIf sNak_M_sGender = "MALE" And sNak_F_sGender = "ENUCH" Then
        tt ("     sGender of boy's Nakshatra is 'MALE' and that of girl's is 'ENUCH'.  Hence, moderate")
        tt ("matching is indicated.")
        sGender = "Suitable"
    ElseIf sNak_M_sGender = "FEMALE" And sNak_F_sGender = "FEMALE" Then
        tt ("     sGender of Nakshatras relating to both (boy and girl) are same 'FEMALE'. Hence, good")
        tt ("matching is indicated.")
        sGender = "Suitable"
    ElseIf sNak_M_sGender = "FEMALE" And sNak_F_sGender = "ENUCH" Then
        tt ("     sGender of boy's Nakshatra is 'MALE' and that of girl's is 'ENUCH'.  Hence, moderate")
        tt ("matching is indicated.")
        sGender = "Suitable"
    ElseIf sNak_M_sGender = "ENUCH" And sNak_F_sGender = "ENUCH" Then
        tt ("     sGender of Nakshatras relating to both (boy and girl)  are  same  'ENUCH'. Therefore")
        tt ("neutral matching is indicated.")
        sGender = "Suitable"
    End If
End Sub


Private Sub Gotra_Vivah_Vichar()
    'GOTRA MATCHING 'MARRIAGE MARRIED LIFE & CHILDREN' BY KRISHNAMUTRY, PAGE 43-44
    '               PRASHANA-MARG, CHAPTER-21, SALOK___, page____.
    'Dim iX, iY As Integer
    Dim sNak_Gotra_M, sNak_Gotra_F As String
    sNak_Gotra_M = ""
    sNak_Gotra_F = ""

    tt ("(11) GOTRA MATCH OF NAKSHATRA")

    If dPlt_Male(3) >= 276.6666 Then
        'If dPlt_Male(3) >= 276.6666 And dPlt_Male(3) <= 280.8888, 'Abhijit' prevails.
        If dPlt_Male(3) <= 280.8888 Then
            iX = 22 'Abhijit
        Else
            iX = iNakNum_M + 1 'Abhijit sahit Nakshatar Sankhya of boy ahead of Abhijit which makes 28.
        End If
    End If
    '-----------

    If dPlt(3) >= 276.6666 Then
        If dPlt(3) <= 280.8888 Then
            iY = 22 'Abhijit
        Else
            iY = iNakNum_F + 1 'Abhijit sahit Nakshatar Sankhya of boy ahead of Abhijit which makes 28.
        End If
    End If
    '-----------

    'Gotra of Male's Nakshatra
    If iX >= 1 And iX <= 4 Then
        sNak_Gotra_M = "MARICHI"
    ElseIf iX >= 5 And iX <= 8 Then
        sNak_Gotra_M = "VASHISTA"
    ElseIf iX >= 9 And iX <= 12 Then
        sNak_Gotra_M = "ANGIRA"
    ElseIf iX >= 13 And iX <= 16 Then
        sNak_Gotra_M = "ATTARI"
    ElseIf iX >= 17 And iX <= 20 Then
        sNak_Gotra_M = "PULASTYA"
    ElseIf iX >= 21 And iX <= 24 Then
        sNak_Gotra_M = "PULASHA"
    ElseIf iX >= 25 And iX <= 28 Then
        sNak_Gotra_M = "KRITHU"
    End If

    'Gotra of Female's Nakshatra
    If iY >= 1 And iY <= 4 Then
        sNak_Gotra_F = "MARICHI"
    ElseIf iY >= 5 And iY <= 8 Then
        sNak_Gotra_F = "VASHISTA"
    ElseIf iY >= 9 And iY <= 12 Then
        sNak_Gotra_F = "ANGIRA"
    ElseIf iY >= 13 And iY <= 16 Then
        sNak_Gotra_F = "ATTARI"
    ElseIf iY >= 17 And iY <= 20 Then
        sNak_Gotra_F = "PULASTYA"
    ElseIf iY >= 21 And iY <= 24 Then
        sNak_Gotra_F = "PULASHA"
    ElseIf iY >= 25 And iY <= 28 Then
        sNak_Gotra_F = "KRITHU"
    End If

    If sNak_Gotra_M = sNak_Gotra_F Then
        tt ("     As GOTRA of boy's and girl's Nakshatras are same, i.e. " & sNak_Gotra_F & " so this match is inauspicious.")
        tt ("It threatens danger to either and it brings misfortune to both.")
        sNak_Gotra = "Unsuitable"
    Else
        tt ("     As GOTRA of boy's and girl's Nakshatras are different, i.e. " & sNak_Gotra_M & " and " & sNak_Gotra_F & " respectively,")
        tt ("so this match is auspicious. It will bring better fortune to both.")
        sNak_Gotra = "Suitable"
    End If
End Sub


Private Sub Rajju_Vichar()
    'RAJJU VICHAR  Page-427
    'Ashwini se prarambh kar 3-3 nakshatar ek-ek anguli par yathakram se sthapit karne chahiyen.
    'Dampati ke janam nakshatar ek hi anguli par hone par varjit hote hain. (Prashan Marg, Adhyaya-21, Salok-57, Page-427)

    sSaloka = "     DASRAT TRIKAM TRAIKAM KALPYAM TRAYANGULISU KRAMAT KRAMAT" & Chr(13) & _
              "     EKANGULIGATE      VARJYE        DAMPTYORJANAM      TARKE (Prasna Marg,C23,57,P427)"

    tt ("(12) 'RAJJU' KOOT : This Koot gives courage to the girl that her husband  will  outlive")
    tt ("her after leading the wedded life for long Number of years.")

    sRajju_Maitri = "Unsuitable"

    If (iNakNum_M <= 3 And iNakNum_F <= 3) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
    ElseIf (iNakNum_M >= 4 And iNakNum_M <= 6) And (iNakNum_F >= 4 And iNakNum_F <= 6) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 7 And iNakNum_M <= 9) And (iNakNum_F >= 7 And iNakNum_F <= 9) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 10 And iNakNum_M <= 12) And (iNakNum_F >= 10 And iNakNum_F <= 12) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 13 And iNakNum_M <= 15) And (iNakNum_F >= 13 And iNakNum_F <= 15) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 16 And iNakNum_M <= 18) And (iNakNum_F >= 16 And iNakNum_F <= 18) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 19 And iNakNum_M <= 21) And (iNakNum_F >= 19 And iNakNum_F <= 21) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 22 And iNakNum_M <= 24) And (iNakNum_F >= 21 And iNakNum_F <= 24) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    ElseIf (iNakNum_M >= 25 And iNakNum_M <= 27) And (iNakNum_F >= 25 And iNakNum_F <= 27) Then
        tt ("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.")
        tt (sSaloka)
    Else
        tt ("     As RAJJUs of boy and girl are different, so  auspicious compatibility is indicated.")
        sRajju_Maitri = "Suitable"
        tt (sSaloka)
    End If

End Sub


Private Sub Aaya_Vayaya_Vichar()
    Dim iX As Integer, iY As Integer
    'INCOME & EXPENDITURE CONSIDERATION (AAYA-VAYAYA VICHAR, Prashna Marg, Chapter-21, Saloka-63, Page-425-428)

    iX = iNakNum_M - iNakNum_F + 1
    If iX < 1 Then iX = iX + 27
    iX = (iX * 3) Mod 7 'This is Income : Aaya

    iY = iNakNum_F - iNakNum_M + 1
    If iY < 1 Then iY = iY + 27
    iY = (iY * 3) Mod 7 'This is Expenditure : Vyaya

    tt ("INCOME-EXPENDITURE CONSIDERATION : Prashna Marg, C21, S63, P428)")
    If iX = 7 And iY = 7 Then
        tt ("INCOME-EXPENDITURE CONSIDERATION : Prashna Marg, C21, S63, P428)")
        tt ("      Income and expenditure as calculated through Nakshatras of boy-girl is equal and")
        tt ("to the maximum of 7 points.  Financially, this bride will prove very lucky.")
    ElseIf iX > iY Then
        tt ("      Income will be more than expenditure as calculated through Nakshatras of boy-girl")
        tt ("Marrying this bride will confer upon the boy with property of varied types.")
    ElseIf iX < iY Then
        tt ("      Expenses will be more than income as calculated through Nakshatras of boy and girl")
    ElseIf iX = iY Then
        tt ("      Expenses will be equal to income as calculated through Nakshatras of boy and girl")
    End If
End Sub



Private Sub How2Deal_Spouse(ByVal iRasiM As Integer, ByVal iRasiF As Integer)
    '    '1. How to deal spouse born in any of the 12 signs.
    '    '2. A person born in a particular sign's guide to deal with spouse born in any of 12 signs.

'     sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" _
'                       & sFilePath & "\Indu.mdb;Persist Security Info=False"
'    Set conn = New ADODB.Connection
'    Set rsPlaceSub = New ADODB.Recordset
'    conn.Open sConnectionString
'
'        Dim sCol As String
'        Dim sRow As String
'        Dim iNum As Integer
'
'        If afrm_Data_Entry.chkIsSpsFemale.Checked = True Then
'            'Variable sGender is meant for Native's Sex.
'            sRow = CStr(iRasiNum_M)
'            sCol = CStr(iRasiNum_F)
'            iNum = CInt(sCol)
'        Else
'            sRow = CStr(iRasiNum_F)
'            sCol = CStr(iRasiNum_M)
'            iNum = CInt(sRow)
'        End If
'    '    'How to deal spouse born in any of the 12 signs.
'   SqlQyery = "select * from Sign_Reading where  ID=" & iNum
'
'    rsPlaceSub.Open sSqlQuery, conn, adOpenStatic, adLockReadOnly, adCmdText
'    '    'sCol = "Spouse" & Trim(CStr(iNum))
'        Txt = Space(5) & rsPlaceSub.Fields("How2dealSpouse")
'        Stop
    '    '-------------------------------------------
    '    iDataSet.Clear()
'        PrintLine(2, Txt)

    '    'If I am Arian, how should I deal with a spouse born in any of 12 signs i.e. Aries, Taurus ......
    '    sCommand.CommandText = "select * from Sign_Reading where  ID=" & sRow
    '    sCommand.Connection = sConnectionstring
    '    sDataAdapter.SelectCommand = sCommand
    '    sDataAdapter.Fill(iDataSet)

    '    sCol = "Spouse" & Trim(CStr(iNum))
    '    Txt = Space(5) & CStr(iDataSet.Tables(0).Rows(0)(sCol))
    '    '-------------------------------------------
    '    iDataSet.Clear()
    '    PrintLine(2, Txt)

End Sub
