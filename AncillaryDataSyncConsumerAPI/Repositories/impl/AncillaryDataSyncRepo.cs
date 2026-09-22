using Dapper;
using Devart.Data.Oracle;
using AncillaryDataSyncConsumerAPI.Repositories.BaseRepo;
using AncillaryDataSyncConsumerAPI.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NOAR.INFRA.Models.DataModels;
using System.Data;

namespace AncillaryDataSyncConsumerAPI.Repositories.impl
{
    public class AncillaryDataSyncRepo : AncillaryDataPullServicesBaseRepo, IAncillaryDataSyncRepo
    {
        public AncillaryDataSyncRepo(IConfiguration config, ILogger<AncillaryDataSyncRepo> logger) : base(config, logger)
        {
            _logger.LogInformation("Object creation request for AncillaryRepo");
        }
        public void SaveAncillaryShortfallForDataSync(List<Sellerwisedetailslist> sellerWiseDetailsList, int trasRLDCGeneratorMasterId)
        {
            List<AncillaryShortfallIndividualRepoModel> ancillaryShortfallRepoModel;
            _methodName = "SaveAncillaryShortfallForDataSync";
            _logger.LogDebug($"Entered :{ _methodName}");
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Direct = true;
                    connection.AutoCommit = true;
                    connection.Open();

                    List<AncillaryShortfallIndividualRepoModel> ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList = new List<AncillaryShortfallIndividualRepoModel>();
                    List<int> masterID = new List<int>();
                    List<int> TimeBlockId = new List<int>();

                    foreach (var sellerWiseDetails in sellerWiseDetailsList)
                    {
                        List<decimal> dummy = new List<decimal>();
                        masterID = new List<int>();
                        TimeBlockId = new List<int>();
                        ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList = new List<AncillaryShortfallIndividualRepoModel>();
                        AncillaryShortfallRepoModel ancillaryShortfallRepoModelNetSchSumAndDecDet = new AncillaryShortfallRepoModel();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL = sellerWiseDetails.NetScheduleSummary.AS_SHORTFALL == null ? dummy : sellerWiseDetails.NetScheduleSummary.AS_SHORTFALL.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY = sellerWiseDetails.NetScheduleSummary.AS_EMERGENCY == null ? dummy : sellerWiseDetails.NetScheduleSummary.AS_EMERGENCY.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED = sellerWiseDetails.NetScheduleSummary.SCED == null ? dummy : sellerWiseDetails.NetScheduleSummary.SCED.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX = sellerWiseDetails.NetScheduleSummary.MBAS_DAM_IEX == null ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_DAM_IEX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI = sellerWiseDetails.NetScheduleSummary.MBAS_DAM_PXI == null ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_DAM_PXI.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX = sellerWiseDetails.NetScheduleSummary.MBAS_DAM_HPX == null ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_DAM_HPX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX = sellerWiseDetails.NetScheduleSummary.MBAS_RTM_IEX == null ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_RTM_IEX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI = sellerWiseDetails.NetScheduleSummary.MBAS_RTM_PXI == null ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_RTM_PXI.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX = sellerWiseDetails.NetScheduleSummary.MBAS_RTM_HPX == null ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_RTM_HPX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL = sellerWiseDetails.NetScheduleSummary.NET_Total == null ? dummy : sellerWiseDetails.NetScheduleSummary.NET_Total.Split(',').Select(decimal.Parse).ToList();


                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT = sellerWiseDetails.DeclarationDetails.SellerOnbarInput == null ? dummy : sellerWiseDetails.DeclarationDetails.SellerOnbarInput.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR = sellerWiseDetails.DeclarationDetails.NormativeDCOnbar == null ? dummy : sellerWiseDetails.DeclarationDetails.NormativeDCOnbar.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD = sellerWiseDetails.DeclarationDetails.DCOnBarForSchd == null ? dummy : sellerWiseDetails.DeclarationDetails.DCOnBarForSchd.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR = sellerWiseDetails.DeclarationDetails.DCOffBar == null ? dummy : sellerWiseDetails.DeclarationDetails.DCOffBar.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL = sellerWiseDetails.DeclarationDetails.SellerDCTotal == null ? dummy : sellerWiseDetails.DeclarationDetails.SellerDCTotal.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP = sellerWiseDetails.DeclarationDetails.RampUp == null ? dummy : sellerWiseDetails.DeclarationDetails.RampUp.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN = sellerWiseDetails.DeclarationDetails.RampDown == null ? dummy : sellerWiseDetails.DeclarationDetails.RampDown.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN = sellerWiseDetails.DeclarationDetails.Techmin == null ? dummy : sellerWiseDetails.DeclarationDetails.Techmin.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_COMMENTS = sellerWiseDetails.DeclarationDetails.Comments == null ? "" : sellerWiseDetails.DeclarationDetails.Comments;
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_REVISION_NO = sellerWiseDetails.DeclarationDetails.RevisionNo;
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_ACRONYM = sellerWiseDetails.DeclarationDetails.SellerAcr == null ? "" : sellerWiseDetails.DeclarationDetails.SellerAcr;


                        ancillaryShortfallRepoModelNetSchSumAndDecDet.ACRONYM = sellerWiseDetails.Acronym == null ? "" : sellerWiseDetails.Acronym;

                        //ancillaryShortfallRepoModelNetSchSumAndDecDetList.Add(ancillaryShortfallRepoModelNetSchSumAndDecDet);

                        for (int i = 0; i < 96; i++)
                        {
                            AncillaryShortfallIndividualRepoModel ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet = new AncillaryShortfallIndividualRepoModel();
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL[i] : 0;

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_COMMENTS = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_COMMENTS;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_REVISION_NO = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_REVISION_NO;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_ACRONYM = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_ACRONYM;

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.ACRONYM = ancillaryShortfallRepoModelNetSchSumAndDecDet.ACRONYM;
                            masterID.Add(trasRLDCGeneratorMasterId);
                            TimeBlockId.Add(i + 1);

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Add(ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet);
                        }



                        using (OracleCommand command = connection.CreateCommand())
                        {
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_DATA_SYNC;
                            decimal[] NET_SCHD_SUMM_AS_SHORTFALL = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_AS_SHORTFALL).ToArray();
                            decimal[] NET_SCHD_SUMM_AS_EMERGENCY = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_AS_EMERGENCY).ToArray();
                            decimal[] NET_SCHD_SUMM_SCED = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_SCED).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_DAM_IEX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_IEX).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_DAM_PXI = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_PXI).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_DAM_HPX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_HPX).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_RTM_IEX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_IEX).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_RTM_PXI = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_PXI).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_RTM_HPX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_HPX).ToArray();
                            decimal[] NET_SCHD_SUMM_NET_TOTAL = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_NET_TOTAL).ToArray();

                            decimal[] DEC_DET_SELLER_ONBAR_INPUT = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_SELLER_ONBAR_INPUT).ToArray();
                            decimal[] DEC_DET_NORMATIVE_DC_ONBAR = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_NORMATIVE_DC_ONBAR).ToArray();
                            decimal[] DEC_DET_DC_ONBAR_FOR_SCHD = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_DC_ONBAR_FOR_SCHD).ToArray();
                            decimal[] DEC_DET_DC_OFF_BAR = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_DC_OFF_BAR).ToArray();
                            decimal[] DEC_DET_SELLER_DC_TOTAL = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_SELLER_DC_TOTAL).ToArray();
                            decimal[] DEC_DET_RAMP_UP = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_RAMP_UP).ToArray();
                            decimal[] DEC_DET_RAMP_DOWN = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_RAMP_DOWN).ToArray();
                            decimal[] DEC_DET_TECH_MIN = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_TECH_MIN).ToArray();
                            string[] DEC_DET_COMMENTS = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_COMMENTS).ToArray();
                            decimal[] DEC_DET_REVISION_NO = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_REVISION_NO).ToArray();
                            string[] ACRONYM = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.ACRONYM).ToArray();
                            string[] DEC_DET_ACRONYM = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_ACRONYM).ToArray();
                            int[] TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID = masterID.ToArray();
                            int[] TIME_BLOCK_ID = TimeBlockId.ToArray();




                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_SHORTFALL, NET_SCHD_SUMM_AS_SHORTFALL);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_EMERGENCY, NET_SCHD_SUMM_AS_EMERGENCY);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_SCED, NET_SCHD_SUMM_SCED);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_IEX, NET_SCHD_SUMM_MBAS_DAM_IEX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_PXI, NET_SCHD_SUMM_MBAS_DAM_PXI);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_HPX, NET_SCHD_SUMM_MBAS_DAM_HPX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_IEX, NET_SCHD_SUMM_MBAS_RTM_IEX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_PXI, NET_SCHD_SUMM_MBAS_RTM_PXI);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_HPX, NET_SCHD_SUMM_MBAS_RTM_HPX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL, NET_SCHD_SUMM_NET_TOTAL);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_ONBAR_INPUT, DEC_DET_SELLER_ONBAR_INPUT);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_NORMATIVE_DC_ONBAR);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_DC_ONBAR_FOR_SCHD, DEC_DET_DC_ONBAR_FOR_SCHD);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_DC_OFF_BAR, DEC_DET_DC_OFF_BAR);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL, DEC_DET_SELLER_DC_TOTAL);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP, DEC_DET_RAMP_UP);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN, DEC_DET_RAMP_DOWN);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN, DEC_DET_TECH_MIN);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_COMMENTS, DEC_DET_COMMENTS);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_REVISION_NO, DEC_DET_REVISION_NO);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ACRONYM, ACRONYM);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID, TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID, TIME_BLOCK_ID);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_ACRONYM, DEC_DET_ACRONYM);

                            command.ExecuteArray(ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Count);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);
                throw e;
            }
            _logger.LogDebug($"Exited :{ _methodName}");
        }
        public int SaveAncillaryShortfallMasterForDataSync(AncillaryShortfallModels ancillaryShortfallMasteData, int regionId, int isActive)
        {
            _methodName = "SaveAncillaryShortfallMasterForDataSync";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            int id = 0;
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_MASTER_DATA_SYNC;
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_FULL_SCHD_REVISION_NO, ancillaryShortfallMasteData.fullschdRevisionNo);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REMARKS, ancillaryShortfallMasteData.scheduleRemarks);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_API_REMARKS, ancillaryShortfallMasteData.apiRemarks);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME, ancillaryShortfallMasteData.schedulePublishedTime);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID, regionId);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_IS_ACTIVE, isActive);
                            command.Parameters.Add(UtilConstants.FIELD_ID, OracleDbType.Number, ParameterDirection.ReturnValue);
                            command.Parameters.Add(Constants.FIELD_DATE_ID, DateFunctionalities.getDateInNumberFormat(ancillaryShortfallMasteData.Date));

                            command.ExecuteNonQuery();
                            id = Convert.ToInt32(command.Parameters[UtilConstants.FIELD_ID].Value);
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                            throw ex;
                        }
                        return id;
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogInformation(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
                throw e;
            }
        }
        public void DeleteAncillaryShortfallForDataSync(int regionId , string currDate)
        {
            _methodName = "DeleteAncillaryShortfallForDataSync";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
       
            try
            {
                //delete data from child table before deleting data from parent table
                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_DELETE_ANCILLARY_SHORTFALL_DATA_SYNC;
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID, regionId);
                            command.Parameters.Add(Constants.FIELD_DATE_ID, currDate);
                            command.ExecuteNonQuery();
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                            throw ex;
                        }
                    }
                }

                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_DELETE_ANCILLARY_SHORTFALL_MASTER_DATA_SYNC;
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID, regionId);
                            command.Parameters.Add(Constants.FIELD_DATE_ID, currDate);
                            command.ExecuteNonQuery();
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogInformation(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
                throw e;
            }
        }

        public void SaveCentralizedGeneratorScheduleDataSync(List<Sellerwisedetailslist> sellerWiseDetailsList, Dictionary<int, int> parentDataList, List<TRASwbesNoarMappingModel> mappingDataList)
        {
            //List<AncillaryShortfallIndividualRepoModel> ancillaryShortfallRepoModel;
            _methodName = "SaveCentralizedGeneratorScheduleDataSync";
            _logger.LogInformation($"Entered :{ _methodName}");
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Direct = true;
                    connection.AutoCommit = true;
                    connection.Open();

                    List<AncillaryShortfallIndividualRepoModel> ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList = new List<AncillaryShortfallIndividualRepoModel>();
                    List<int> masterID = new List<int>();
                    List<int> TimeBlockId = new List<int>();

                    foreach (var sellerWiseDetails in sellerWiseDetailsList)
                    {
                        List<decimal> dummy = new List<decimal>();
                        masterID = new List<int>();
                        TimeBlockId = new List<int>();
                        ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList = new List<AncillaryShortfallIndividualRepoModel>();
                        AncillaryShortfallRepoModel ancillaryShortfallRepoModelNetSchSumAndDecDet = new AncillaryShortfallRepoModel();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.AS_SHORTFALL) ? dummy : sellerWiseDetails.NetScheduleSummary.AS_SHORTFALL.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.AS_EMERGENCY) ? dummy : sellerWiseDetails.NetScheduleSummary.AS_EMERGENCY.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.SCED) ? dummy : sellerWiseDetails.NetScheduleSummary.SCED.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.MBAS_DAM_IEX) ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_DAM_IEX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.MBAS_DAM_PXI) ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_DAM_PXI.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.MBAS_DAM_HPX) ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_DAM_HPX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.MBAS_RTM_IEX) ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_RTM_IEX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.MBAS_RTM_PXI) ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_RTM_PXI.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.MBAS_RTM_HPX) ? dummy : sellerWiseDetails.NetScheduleSummary.MBAS_RTM_HPX.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL = string.IsNullOrEmpty(sellerWiseDetails.NetScheduleSummary.NET_Total) ? dummy : sellerWiseDetails.NetScheduleSummary.NET_Total.Split(',').Select(decimal.Parse).ToList();


                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.SellerOnbarInput) ? dummy : sellerWiseDetails.DeclarationDetails.SellerOnbarInput.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.NormativeDCOnbar) ? dummy : sellerWiseDetails.DeclarationDetails.NormativeDCOnbar.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.DCOnBarForSchd) ? dummy : sellerWiseDetails.DeclarationDetails.DCOnBarForSchd.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.DCOffBar) ? dummy : sellerWiseDetails.DeclarationDetails.DCOffBar.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.SellerDCTotal) ? dummy : sellerWiseDetails.DeclarationDetails.SellerDCTotal.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.RampUp) ? dummy : sellerWiseDetails.DeclarationDetails.RampUp.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.RampDown) ? dummy : sellerWiseDetails.DeclarationDetails.RampDown.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN = string.IsNullOrEmpty(sellerWiseDetails.DeclarationDetails.Techmin) ? dummy : sellerWiseDetails.DeclarationDetails.Techmin.Split(',').Select(decimal.Parse).ToList();
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_COMMENTS = sellerWiseDetails.DeclarationDetails.Comments == null ? "" : sellerWiseDetails.DeclarationDetails.Comments;
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_REVISION_NO = sellerWiseDetails.DeclarationDetails.RevisionNo;
                        ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_ACRONYM = sellerWiseDetails.DeclarationDetails.SellerAcr == null ? "" : sellerWiseDetails.DeclarationDetails.SellerAcr;


                        ancillaryShortfallRepoModelNetSchSumAndDecDet.ACRONYM = sellerWiseDetails.Acronym == null ? "" : sellerWiseDetails.Acronym;

                        //ancillaryShortfallRepoModelNetSchSumAndDecDetList.Add(ancillaryShortfallRepoModelNetSchSumAndDecDet);

                        for (int i = 0; i < 96; i++)
                        {
                            AncillaryShortfallIndividualRepoModel ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet = new AncillaryShortfallIndividualRepoModel();
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_SHORTFALL[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_AS_EMERGENCY[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_SCED[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_IEX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_PXI[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_DAM_HPX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_IEX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_PXI[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_MBAS_RTM_HPX[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL = ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.NET_SCHD_SUMM_NET_TOTAL[i] : 0;

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_DC_TOTAL[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_UP[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_RAMP_DOWN[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_TECH_MIN[i] : 0;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_COMMENTS = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_COMMENTS;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_REVISION_NO = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_REVISION_NO;
                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.DEC_DET_ACRONYM = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_ACRONYM;

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.ACRONYM = ancillaryShortfallRepoModelNetSchSumAndDecDet.ACRONYM;
                            int regionId = mappingDataList.Where(d => d.WbesAcronym == ancillaryShortfallRepoModelNetSchSumAndDecDet.ACRONYM).Select(x => x.RegionId).FirstOrDefault();
                            if (regionId > 0)
                            {
                                int parentTableId = parentDataList.ContainsKey(regionId) ? parentDataList[regionId] : 0;
                                masterID.Add(parentTableId);
                            }
                            else
                            {
                                masterID.Add(-1);
                            }
                            TimeBlockId.Add(i + 1);

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Add(ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet);
                        }



                        using (OracleCommand command = connection.CreateCommand())
                        {
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_DATA_SYNC;
                            decimal[] NET_SCHD_SUMM_AS_SHORTFALL = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_AS_SHORTFALL).ToArray();
                            decimal[] NET_SCHD_SUMM_AS_EMERGENCY = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_AS_EMERGENCY).ToArray();
                            decimal[] NET_SCHD_SUMM_SCED = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_SCED).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_DAM_IEX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_IEX).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_DAM_PXI = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_PXI).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_DAM_HPX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_HPX).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_RTM_IEX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_IEX).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_RTM_PXI = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_PXI).ToArray();
                            decimal[] NET_SCHD_SUMM_MBAS_RTM_HPX = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_HPX).ToArray();
                            decimal[] NET_SCHD_SUMM_NET_TOTAL = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.NET_SCHD_SUMM_NET_TOTAL).ToArray();

                            decimal[] DEC_DET_SELLER_ONBAR_INPUT = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_SELLER_ONBAR_INPUT).ToArray();
                            decimal[] DEC_DET_NORMATIVE_DC_ONBAR = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_NORMATIVE_DC_ONBAR).ToArray();
                            decimal[] DEC_DET_DC_ONBAR_FOR_SCHD = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_DC_ONBAR_FOR_SCHD).ToArray();
                            decimal[] DEC_DET_DC_OFF_BAR = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_DC_OFF_BAR).ToArray();
                            decimal[] DEC_DET_SELLER_DC_TOTAL = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_SELLER_DC_TOTAL).ToArray();
                            decimal[] DEC_DET_RAMP_UP = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_RAMP_UP).ToArray();
                            decimal[] DEC_DET_RAMP_DOWN = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_RAMP_DOWN).ToArray();
                            decimal[] DEC_DET_TECH_MIN = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_TECH_MIN).ToArray();
                            string[] DEC_DET_COMMENTS = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_COMMENTS).ToArray();
                            decimal[] DEC_DET_REVISION_NO = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_REVISION_NO).ToArray();
                            string[] ACRONYM = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.ACRONYM).ToArray();
                            string[] DEC_DET_ACRONYM = ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Select(el => el.DEC_DET_ACRONYM).ToArray();
                            int[] TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID = masterID.ToArray();
                            int[] TIME_BLOCK_ID = TimeBlockId.ToArray();




                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_SHORTFALL, NET_SCHD_SUMM_AS_SHORTFALL);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_EMERGENCY, NET_SCHD_SUMM_AS_EMERGENCY);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_SCED, NET_SCHD_SUMM_SCED);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_IEX, NET_SCHD_SUMM_MBAS_DAM_IEX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_PXI, NET_SCHD_SUMM_MBAS_DAM_PXI);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_HPX, NET_SCHD_SUMM_MBAS_DAM_HPX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_IEX, NET_SCHD_SUMM_MBAS_RTM_IEX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_PXI, NET_SCHD_SUMM_MBAS_RTM_PXI);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_HPX, NET_SCHD_SUMM_MBAS_RTM_HPX);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL, NET_SCHD_SUMM_NET_TOTAL);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_ONBAR_INPUT, DEC_DET_SELLER_ONBAR_INPUT);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_NORMATIVE_DC_ONBAR);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_DC_ONBAR_FOR_SCHD, DEC_DET_DC_ONBAR_FOR_SCHD);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_DC_OFF_BAR, DEC_DET_DC_OFF_BAR);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL, DEC_DET_SELLER_DC_TOTAL);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP, DEC_DET_RAMP_UP);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN, DEC_DET_RAMP_DOWN);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN, DEC_DET_TECH_MIN);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_COMMENTS, DEC_DET_COMMENTS);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_REVISION_NO, DEC_DET_REVISION_NO);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ACRONYM, ACRONYM);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID, TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID, TIME_BLOCK_ID);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_ACRONYM, DEC_DET_ACRONYM);

                            command.ExecuteArray(ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Count);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.Message + ":: " + e.StackTrace);
                throw e;
            }
            _logger.LogInformation($"Exited :{ _methodName}");
        }
    }
}
