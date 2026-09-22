using AncillaryDataPullConsumerAPI.Repositories.BaseRepo;
using AncillaryDataPullConsumerAPI.Utils;
using Dapper;
using Devart.Data.Oracle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.DataModels.Ancillary;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryDataPullConsumerAPI.Repositories.impl
{
    public class AncillaryDataPullRepo : AncillaryDataPullServicesBaseRepo, IAncillaryDataPullRepo
    {
        public AncillaryDataPullRepo(IConfiguration config, ILogger<AncillaryDataPullRepo> logger) : base(config, logger)
        {
            _logger.LogInformation("Object creation request for AncillaryRepo");
        }
        public void SaveAncillaryShortfallData(List<Sellerwisedetailslist> sellerWiseDetailsList, int trasRLDCGeneratorMasterId)
        {
            List<AncillaryShortfallIndividualRepoModel> ancillaryShortfallRepoModel;
            _methodName = "SaveAncillaryShortfallData";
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
                            masterID.Add(trasRLDCGeneratorMasterId);
                            TimeBlockId.Add(i + 1);

                            ancillaryShortfallIndividualRepoModelNetSchSumAndDecDetList.Add(ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet);
                        }



                        using (OracleCommand command = connection.CreateCommand())
                        {
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_DATA;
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
        public int SaveAncillaryShortfallMasterData(AncillaryShortfallModels ancillaryShortfallMasteData, int regionId, int isActive, int revNo)
        {
            _methodName = "SaveAncillaryShortfallMasterData";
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
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_MASTER_DATA;
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_DATES, DateFunctionalities.getDateInNumberFormat(ancillaryShortfallMasteData.Date));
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
        public void SaveAncillaryShortfallArchiveData(List<AncillaryShortfallArchiveModel> ancillaryShortfallArchiveModelList)
        {
            _methodName = "SaveAncillaryShortfallArchiveData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            int activeRevNo = 0;
            int rows = -1;
            const int batchSize = UtilConstants.BATCH_SIZE;
            decimal limit = 1;
            if (ancillaryShortfallArchiveModelList.Count > batchSize)
                limit = Math.Round((decimal)ancillaryShortfallArchiveModelList.Count / batchSize, 2);
            int counterLimit = (int)Math.Ceiling(limit);
            try
            {
                _methodName = "SaveAncillaryShortfallArchiveData";
                _logger.LogDebug($"Entered :{ _methodName}");
                try
                {
                    using (OracleConnection connection = getConnection())
                    {
                        connection.Direct = true;
                        connection.AutoCommit = true;
                        connection.Open();
                        for (int i = 0; i < counterLimit; i++)
                        {
                            List<AncillaryShortfallArchiveModel> ancillaryShortfallArchiveModel = ancillaryShortfallArchiveModelList.Skip(i * batchSize).Take(batchSize).ToList();
                            if (ancillaryShortfallArchiveModel == null || ancillaryShortfallArchiveModel.Count == 0)
                                return;
                            using (OracleCommand command = connection.CreateCommand())
                            {
                                command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_ARCHIVE_DATA;
                                string[] NET_SCHD_SUMM_AS_SHORTFALL = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_AS_SHORTFALL).ToArray();
                                string[] NET_SCHD_SUMM_AS_EMERGENCY = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_AS_EMERGENCY).ToArray();
                                string[] NET_SCHD_SUMM_SCED = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_SCED).ToArray();
                                string[] NET_SCHD_SUMM_MBAS_DAM_IEX = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_IEX).ToArray();
                                string[] NET_SCHD_SUMM_MBAS_DAM_PXI = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_PXI).ToArray();
                                string[] NET_SCHD_SUMM_MBAS_DAM_HPX = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_MBAS_DAM_HPX).ToArray();
                                string[] NET_SCHD_SUMM_MBAS_RTM_IEX = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_IEX).ToArray();
                                string[] NET_SCHD_SUMM_MBAS_RTM_PXI = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_PXI).ToArray();
                                string[] NET_SCHD_SUMM_MBAS_RTM_HPX = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_MBAS_RTM_HPX).ToArray();
                                string[] NET_SCHD_SUMM_NET_TOTAL = ancillaryShortfallArchiveModel.Select(el => el.NET_SCHD_SUMM_NET_TOTAL).ToArray();

                                string[] DEC_DET_SELLER_ONBAR_INPUT = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_SELLER_ONBAR_INPUT).ToArray();
                                string[] DEC_DET_NORMATIVE_DC_ONBAR = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_NORMATIVE_DC_ONBAR).ToArray();
                                string[] DEC_DET_DC_ONBAR_FOR_SCHD = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_DC_ONBAR_FOR_SCHD).ToArray();
                                string[] DEC_DET_DC_OFF_BAR = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_DC_OFF_BAR).ToArray();
                                string[] DEC_DET_SELLER_DC_TOTAL = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_SELLER_DC_TOTAL).ToArray();
                                string[] DEC_DET_RAMP_UP = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_RAMP_UP).ToArray();
                                string[] DEC_DET_RAMP_DOWN = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_RAMP_DOWN).ToArray();
                                string[] DEC_DET_TECH_MIN = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_TECH_MIN).ToArray();
                                string[] DEC_DET_COMMENTS = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_COMMENTS).ToArray();
                                decimal[] DEC_DET_REVISION_NO = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_REVISION_NO).ToArray();
                                string[] DEC_DET_ACRONYM = ancillaryShortfallArchiveModel.Select(el => el.DEC_DET_ACRONYM).ToArray();

                                string[] ACRONYM = ancillaryShortfallArchiveModel.Select(el => el.ACRONYM).ToArray();
                                string[] DATE = ancillaryShortfallArchiveModel.Select(el => el.DATE).ToArray();
                                int[] FULL_SCHD_REVISION_NO = ancillaryShortfallArchiveModel.Select(el => el.FULL_SCHD_REVISION_NO).ToArray();
                                string[] SCHEDULE_REMARKS = ancillaryShortfallArchiveModel.Select(el => el.SCHEDULE_REMARKS).ToArray();
                                object[] API_REMARKS = ancillaryShortfallArchiveModel.Select(el => el.API_REMARKS).ToArray();
                                DateTime[] SCHEDULE_PUBLISHED_TIME = ancillaryShortfallArchiveModel.Select(el => el.SCHEDULE_PUBLISHED_TIME).ToArray();

                                int[] REGION_ID = ancillaryShortfallArchiveModel.Select(el => el.REGION_ID).ToArray();
                                int[] ARCHIVE_REVISION_NO = ancillaryShortfallArchiveModel.Select(el => el.ARCHIVE_REVISION_NO).ToArray();
                                int[] IS_ACTIVE = ancillaryShortfallArchiveModel.Select(el => el.IS_ACTIVE).ToArray();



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
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_ACRONYM, DEC_DET_ACRONYM);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ACRONYM, ACRONYM);
                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_DATES, DATE);
                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_FULL_SCHD_REVISION_NO, FULL_SCHD_REVISION_NO);
                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REMARKS, SCHEDULE_REMARKS);
                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_API_REMARKS, API_REMARKS);
                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME, SCHEDULE_PUBLISHED_TIME);


                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID, REGION_ID);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ARCHIVE_ID, ARCHIVE_REVISION_NO);
                                command.Parameters.Add(Constants.FIELD_TRAS_MASTER_IS_ACTIVE, IS_ACTIVE);

                                rows = command.ExecuteArray(ancillaryShortfallArchiveModel.Count);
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
            catch (Exception e)
            {
                _logger.LogInformation(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
                throw e;
            }
        }
        public void UpdateAncillaryShortfallArchiveData(int regionId , string currDate)
        {
            _methodName = "UpdateAncillaryShortfallArchiveData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_UPDATE_ANCILLARY_SHORTFALL_ARCHIVE_DATA;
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
        public void DeleteAncillaryShortfallData(int regionId , string currDate)
        {
            _methodName = "DeleteAncillaryShortfallData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
       
            try
            {
                //FIX - delete data from child table before deleting data from parent table
                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_DELETE_ANCILLARY_SHORTFALL_DATA;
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
                            command.CommandText = Constants.QUERY_DELETE_ANCILLARY_SHORTFALL_MASTER_DATA;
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
        public void SaveGeneratorFlagPullData(List<AncillaryShortfallGeneratorFlagPullDataModels> flagPullDataList)
        {
            _methodName = "SaveGeneratorFlagPullData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            int activeRevNo = 0;
            int rows = -1;
            const int batchSize = UtilConstants.BATCH_SIZE;
            decimal limit = 1;
            if (flagPullDataList.Count > batchSize)
                limit = Math.Round((decimal)flagPullDataList.Count / batchSize, 2);
            int counterLimit = (int)Math.Ceiling(limit);
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Direct = true;
                    connection.AutoCommit = true;
                    connection.Open();
                    for (int i = 0; i < counterLimit; i++)
                    {
                        List<AncillaryShortfallGeneratorFlagPullDataModels> flagPullData = flagPullDataList.Skip(i * batchSize).Take(batchSize).ToList();
                        if (flagPullData == null || flagPullData.Count == 0)
                            return;
                        using (OracleCommand command = connection.CreateCommand())
                        {
                            command.CommandText = Constants.QUERY_SAVE_GENERATOR_FLAG_PULL_HISTORY_DATA;
                            int[] DATE_ID = flagPullData.Select(a => a.DateID).ToArray();
                            int[] TIME_BLOCK_ID = flagPullData.Select(a => a.TimeBlockID).ToArray();
                            string[] ACRONYM = flagPullData.Select(a => a.Acronym).ToArray();
                            int[] TECH_MIN_SUPP_REQ = flagPullData.Select(a => a.TechMinSuppRequired).ToArray();
                            int[] IS_EXCLUDED = flagPullData.Select(a => a.IsExcluded).ToArray();
                            int[] IS_OPEN_SUPPORT= flagPullData.Select(a => a.IsOpenSupport).ToArray();
                            string[] CREATED_BY = flagPullData.Select(a => a.CreatedBy).ToArray();
                            int[] IS_ACTIVE = flagPullData.Select(a => a.IsActive).ToArray();

                            command.Parameters.Add(Constants.FIELD_DATE_ID, DATE_ID);
                            command.Parameters.Add(Constants.FIELD_BLOCK_ID, TIME_BLOCK_ID);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ACRONYM, ACRONYM);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_TECH_MIN_REQ, TECH_MIN_SUPP_REQ);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_IS_EXCLUDED, IS_EXCLUDED);
                            command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_IS_OPEN_SUPPORT, IS_OPEN_SUPPORT);
                            command.Parameters.Add(Constants.FIELD_CREATED_BY, CREATED_BY);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_IS_ACTIVE, IS_ACTIVE);
                            rows = command.ExecuteArray(flagPullData.Count);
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
        public void UpdateGeneratorFlagPullDataIsActive(List<AncillaryShortfallGeneratorFlagPullDataModels> flagPullDataList)
        {
            _methodName = "UpdateGeneratorFlagPullDataIsActive";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            const int batchSize = UtilConstants.BATCH_SIZE_MEDIUM;
            decimal limit = 1;
            if (flagPullDataList.Count > batchSize)
                limit = Math.Round((decimal)flagPullDataList.Count / batchSize, 2);
            int counterLimit = (int)Math.Ceiling(limit);
            try
            {
                int[] ID = flagPullDataList.Select(a => a.ID).ToArray();
                string strIDs = String.Join("','", ID);
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    for (int i = 0; i < counterLimit; i++)
                    {
                        List<int> currentBatchIDs  = ID.Skip(i * batchSize).Take(batchSize).ToList();
                        if (currentBatchIDs == null || currentBatchIDs.Count == 0)
                            return;
                        using (OracleCommand command = connection.CreateCommand())
                        {
                            command.CommandText = Constants.QUERY_UPDATE_GENERATOR_FLAG_PULL_HISTORY_DATA_IS_ACTIVE;
                            command.CommandText += " ('" + String.Join("','", currentBatchIDs) + "') ";
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);

            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
        }
        public void UpdateGeneratorDespenseFlagFromPullData(int dateID, int fromTimeblockID, int toTimeblockID)
        {
            _methodName = "UpdateGeneratorDespenseFlagFromPullData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();

                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = Constants.QUERY_UPDATE_GENERATOR_CONFIG_FROM_FLAG_PULL_HISTORY_DATA;
                        command.Parameters.Add(Constants.FIELD_FROM_BLOCK_ID, fromTimeblockID);
                        command.Parameters.Add(Constants.FIELD_TO_BLOCK_ID, toTimeblockID);
                        command.Parameters.Add(Constants.FIELD_DATE_ID, dateID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);

            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
        }

        public void SaveCentralizedGeneratorScheduleData(List<Sellerwisedetailslist> sellerWiseDetailsList, Dictionary<int, int> parentDataList, List<TRASwbesNoarMappingModel> mappingDataList)
        {
            List<AncillaryShortfallIndividualRepoModel> ancillaryShortfallRepoModel;
            _methodName = "SaveAncillaryShortfallData";
            _logger.LogDebug($"Entered :{_methodName}");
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
                            if(regionId > 0)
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
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_DATA;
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
            _logger.LogDebug($"Exited :{_methodName}");
        }
        public int SaveGeneratorScheduleMasterData(TrasWbesGenScheduleModel generatorScheduleMasterData, int regionId, int isActive)
        {
            _methodName = "SaveAncillaryShortfallMasterData";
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
                            command.CommandText = Constants.QUERY_SAVE_ANCILLARY_SHORTFALL_MASTER_DATA;
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_DATES, DateFunctionalities.getDashedDateInNumberFormat(generatorScheduleMasterData.Date));
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_FULL_SCHD_REVISION_NO, generatorScheduleMasterData.FullSchdRevisionNo);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REMARKS, generatorScheduleMasterData.ScheduleRemarks);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_API_REMARKS, generatorScheduleMasterData.ApiRemarks);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME, generatorScheduleMasterData.SchedulePublishedTime);                            
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID, regionId);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_IS_ACTIVE, isActive);
                            command.Parameters.Add(UtilConstants.FIELD_ID, OracleDbType.Number, ParameterDirection.ReturnValue);
                            command.Parameters.Add(Constants.FIELD_DATE_ID, DateFunctionalities.getDashedDateInNumberFormat(generatorScheduleMasterData.Date));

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
        public void SaveEmergencyGeneratorScheduleData(List<EmergencyGeneratorScheduleRepoModel> emergencyScheduleDataList, Dictionary<int, int> parentDataList, List<TRASwbesNoarMappingModel> mappingDataList)
        {
            //List<EmergencyGeneratorScheduleRepoModel> emergencyScheduleRepoModel;
            _methodName = "SaveEmergencyGeneratorScheduleData";
            _logger.LogDebug($"Entered :{_methodName}");
            List<EmergencyGeneratorIndividualScheduleRepoModel> allGeneratorDataList = new List<EmergencyGeneratorIndividualScheduleRepoModel>();
            
            try
            {
                foreach (var scheduleData in emergencyScheduleDataList)
                {
                    for (int i = 0; i < 96; i++)
                    {
                        EmergencyGeneratorIndividualScheduleRepoModel emergencyData = new EmergencyGeneratorIndividualScheduleRepoModel();

                        //emergencySchduleData.DEC_DET_SELLER_ONBAR_INPUT = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_SELLER_ONBAR_INPUT[i] : 0;
                        //emergencySchduleData.DEC_DET_NORMATIVE_DC_ONBAR = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_NORMATIVE_DC_ONBAR[i] : 0;
                        //emergencySchduleData.DEC_DET_DC_ONBAR_FOR_SCHD = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_ONBAR_FOR_SCHD[i] : 0;
                        //emergencySchduleData.DEC_DET_DC_OFF_BAR = ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR.Count() > 0 ? ancillaryShortfallRepoModelNetSchSumAndDecDet.DEC_DET_DC_OFF_BAR[i] : 0;
                        emergencyData.DC = scheduleData.DC != null && scheduleData.DC.Count() > 0 ? scheduleData.DC[i] : 0;
                        emergencyData.RampUp = scheduleData.RampUp != null && scheduleData.RampUp.Count() > 0 ? scheduleData.RampUp[i] : 0;
                        emergencyData.RampDown = scheduleData.RampDown != null && scheduleData.RampDown.Count() > 0 ? scheduleData.RampDown[i] : 0;
                        emergencyData.TechMin = scheduleData.TechMin != null && scheduleData.TechMin.Count() > 0 ? scheduleData.TechMin[i] : 0;
                        emergencyData.ACRONYM = scheduleData.ACRONYM;
                        emergencyData.NetSchedule = scheduleData.NetSchedule.Count() > 0 ? scheduleData.NetSchedule[i] : 0;
                        emergencyData.ThermalScedNormativeAmount = scheduleData.ThermalScedNormativeAmount != null && scheduleData.ThermalScedNormativeAmount.Count() > 0 ? scheduleData.ThermalScedNormativeAmount[i] : 0;

                        emergencyData.SCEDOnbarOCAmount = scheduleData.SCEDOnbarOCAmount != null && scheduleData.SCEDOnbarOCAmount.Count > 0 ? scheduleData.SCEDOnbarOCAmount[i] : 0;
                        emergencyData.SCEDOnbarCCAmount = scheduleData.SCEDOnbarCCAmount != null && scheduleData.SCEDOnbarCCAmount.Count > 0 ? scheduleData.SCEDOnbarCCAmount[i] : 0;
                        emergencyData.IS_INTRA_STATE = scheduleData.IS_INTRA_STATE;
                        emergencyData.TECH_MIN_PERCENT = scheduleData.TECH_MIN_PERCENT != null && scheduleData.TECH_MIN_PERCENT.Count() > 0 ? scheduleData.TECH_MIN_PERCENT[i] : 0;
                        
                        emergencyData.DC_ONBAR_OC = scheduleData.DC_ONBAR_OC != null && scheduleData.DC_ONBAR_OC.Count > 0 ? scheduleData.DC_ONBAR_OC[i] : 0;
                        emergencyData.DC_ONBAR_CC = scheduleData.DC_ONBAR_CC != null && scheduleData.DC_ONBAR_CC.Count > 0 ? scheduleData.DC_ONBAR_CC[i] : 0;
                        emergencyData.DC_OFFBAR = scheduleData.DC_OFFBAR != null && scheduleData.DC_OFFBAR.Count > 0 ? scheduleData.DC_OFFBAR[i] : 0;

                        //ancillaryShortfallIndividualRepoModelNetSchSumAndDecDet.ACRONYM = ancillaryShortfallRepoModelNetSchSumAndDecDet.ACRONYM;

                        //int regionId = mappingDataList.Where(d => d.WbesAcronym == emergencyData.ACRONYM).Select(x => x.RegionId).FirstOrDefault();
                        //if (regionId > 0)
                        //{
                        //    int parentTableId = parentDataList.ContainsKey(regionId) ? parentDataList[regionId] : 0;
                        //    masterID.Add(parentTableId);
                        //}
                        //if (regionId > 0)
                        //{
                        //    int parentTableId = parentDataList.ContainsKey(1) ? parentDataList[1] : 0;
                        //    masterID.Add(parentTableId);
                        //} 
                        //else
                        //{
                        //    masterID.Add(-1);
                        //}
                        int parentTableId = parentDataList.ContainsKey(-1) ? parentDataList[-1] : 0;
                        //masterID.Add(parentTableId);

                        //TimeBlockId.Add(i + 1);
                        emergencyData.TimeBlockId = i + 1;
                        emergencyData.MasterId = parentTableId;

                        allGeneratorDataList.Add(emergencyData);
                    }
                }

                int batchSize = UtilConstants.BATCH_SIZE_BIGGER;
                decimal limit = 1;
                if (allGeneratorDataList.Count > batchSize)
                    limit = Math.Round((decimal)allGeneratorDataList.Count / batchSize, 2);

                int counterLimit = (int)Math.Ceiling(limit);


                using (OracleConnection connection = getConnection())
                {
                    connection.Direct = true;
                    //connection.AutoCommit = true;
                    connection.Open();

                    for (int i = 0; i < counterLimit; i++)
                    {
                        using (OracleCommand command = connection.CreateCommand())
                        {
                            List<EmergencyGeneratorIndividualScheduleRepoModel> batchGenDataList = allGeneratorDataList.Skip(i * batchSize).Take(batchSize).ToList();

                            if (batchGenDataList.Count > 0)
                            {
                                command.CommandText = Constants.QUERY_SAVE_ANCILLARY_EMERGENCY_DATA;
                                decimal[] NET_SCHD_SUMM_NET_TOTAL = batchGenDataList.Select(el => el.NetSchedule).ToArray();
                                decimal[] DEC_DET_SELLER_DC_TOTAL = batchGenDataList.Select(el => el.DC).ToArray();
                                decimal[] DEC_DET_RAMP_UP = batchGenDataList.Select(el => el.RampUp).ToArray();
                                decimal[] DEC_DET_RAMP_DOWN = batchGenDataList.Select(el => el.RampDown).ToArray();
                                decimal[] DEC_DET_TECH_MIN = batchGenDataList.Select(el => el.TechMin).ToArray();
                                decimal[] SCED_ON_BAR_OC_AMOUNT = batchGenDataList.Select(el => el.SCEDOnbarOCAmount).ToArray();
                                decimal[] SCED_ON_BAR_CC_AMOUNT = batchGenDataList.Select(el => el.SCEDOnbarCCAmount).ToArray();
                                string[] ACRONYM = batchGenDataList.Select(el => el.ACRONYM).ToArray();
                                int[] TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID = batchGenDataList.Select(el => el.MasterId).ToArray();
                                int[] TIME_BLOCK_ID = batchGenDataList.Select(el => el.TimeBlockId).ToArray();
                                decimal[] DEC_DET_NORMATIVE_DC_ONBAR = batchGenDataList.Select(el => el.ThermalScedNormativeAmount).ToArray();
                                int[] IS_INTRA_STATE = batchGenDataList.Select(el => el.IS_INTRA_STATE).ToArray();
                                decimal[] TECH_MIN_PERCENT = batchGenDataList.Select(el => el.TECH_MIN_PERCENT).ToArray();
                                decimal[] DC_ONBAR_OC = batchGenDataList.Select(el=>el.DC_ONBAR_OC).ToArray();
                                decimal[] DC_ONBAR_CC = batchGenDataList.Select(el=>el.DC_ONBAR_CC).ToArray();
                                decimal[] DC_OFFBAR = batchGenDataList.Select(el=>el.DC_OFFBAR).ToArray();


                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL, NET_SCHD_SUMM_NET_TOTAL);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL, DEC_DET_SELLER_DC_TOTAL);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP, DEC_DET_RAMP_UP);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN, DEC_DET_RAMP_DOWN);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN, DEC_DET_TECH_MIN);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ACRONYM, ACRONYM);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID, TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID, TIME_BLOCK_ID);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_NORMATIVE_DC_ONBAR);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_SCED_ONBAR_CC_AMOUNT, SCED_ON_BAR_CC_AMOUNT);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_SCED_ONBAR_OC_AMOUNT, SCED_ON_BAR_OC_AMOUNT);
                                command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_IS_INTRA_STATE, IS_INTRA_STATE);
                                command.Parameters.Add(Constants.FIELD_TECH_MIN_PERCENT, TECH_MIN_PERCENT);
                                command.Parameters.Add(Constants.FIELD_DC_ONBAR_OC, DC_ONBAR_OC);
                                command.Parameters.Add(Constants.FIELD_DC_ONBAR_CC, DC_ONBAR_CC);
                                command.Parameters.Add(Constants.FIELD_DC_OFFBAR, DC_OFFBAR);

                                int rowNum = command.ExecuteArray(batchGenDataList.Count);
                            }                                
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.Message + ":: " + e.StackTrace);
                throw e;
            }
            _logger.LogDebug($"Exited :{_methodName}");
        }

        public void DeleteIntraStateData(string currDate)
        {
            _methodName = "DeleteIntraStateData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);

            try
            {
                //FIX - delete data from child table before deleting data from parent table
                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_DELETE_TRAS_INTRA_STATE_DATA;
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
                            command.CommandText = Constants.QUERY_DELETE_TRAS_INTRA_STATE_MASTER_DATA;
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
        public int SaveIntraStateMasterData(TRASIntraStateGeneratorPullModel intraStateMasterData,int revNo, int dateId)
        {
            _methodName = "SaveAncillaryShortfallMasterData";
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
                            command.CommandText = Constants.QUERY_SAVE_INTRA_STATE_MASTER_DATA;
                            command.Parameters.Add(Constants.FIELD_DATE_ID, dateId);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME, intraStateMasterData.currentIST);
                            command.Parameters.Add(Constants.FIELD_TRAS_MASTER_REVISION_NO, revNo);
                            command.Parameters.Add(Constants.FIELD_CREATED_ON, DateFunctionalities.ConvertUTCToIST(DateTime.UtcNow));
                            command.Parameters.Add(UtilConstants.FIELD_ID, OracleDbType.Number, ParameterDirection.ReturnValue);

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

        public void SaveIntraStateDetailData(List<EmergencyGeneratorScheduleRepoModel> emergencyScheduleDataList, Dictionary<int, int> parentDataList)
        {
            //List<EmergencyGeneratorScheduleRepoModel> emergencyScheduleRepoModel;
            _methodName = "SaveIntraStateDetailData";
            _logger.LogDebug($"Entered :{_methodName}");
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Direct = true;
                    connection.AutoCommit = true;
                    connection.Open();

                    List<EmergencyGeneratorIndividualScheduleRepoModel> emergencyDataList = new List<EmergencyGeneratorIndividualScheduleRepoModel>();
                    List<int> masterID = new List<int>();
                    List<int> TimeBlockId = new List<int>();

                    foreach (var scheduleData in emergencyScheduleDataList)
                    {
                        for (int i = 0; i < 96; i++)
                        {
                            EmergencyGeneratorIndividualScheduleRepoModel emergencyData = new EmergencyGeneratorIndividualScheduleRepoModel();

                            emergencyData.DC = scheduleData.DC != null && scheduleData.DC.Count() > 0 ? scheduleData.DC[i] : 0;
                            emergencyData.RampUp = scheduleData.RampUp != null && scheduleData.RampUp.Count() > 0 ? scheduleData.RampUp[i] : 0;
                            emergencyData.RampDown = scheduleData.RampDown != null && scheduleData.RampDown.Count() > 0 ? scheduleData.RampDown[i] : 0;
                            emergencyData.TechMin = scheduleData.TechMin != null && scheduleData.TechMin.Count() > 0 ? scheduleData.TechMin[i] : 0;
                            emergencyData.ACRONYM = scheduleData.ACRONYM;
                            emergencyData.NetSchedule = scheduleData.NetSchedule.Count() > 0 ? scheduleData.NetSchedule[i] : 0;
                            emergencyData.SCEDOnbarOCAmount = scheduleData.SCEDOnbarOCAmount != null && scheduleData.SCEDOnbarOCAmount.Count > 0 ? scheduleData.SCEDOnbarOCAmount[i] : 0;
                            emergencyData.SCEDOnbarCCAmount = scheduleData.SCEDOnbarCCAmount != null && scheduleData.SCEDOnbarCCAmount.Count > 0 ? scheduleData.SCEDOnbarCCAmount[i] : 0;
                            emergencyData.TECH_MIN_PERCENT = scheduleData.TECH_MIN_PERCENT != null && scheduleData.TECH_MIN_PERCENT.Count() > 0 ? scheduleData.TECH_MIN_PERCENT[i] : 0;

                            int parentTableId = parentDataList.ContainsKey(-1) ? parentDataList[-1] : 0;
                            masterID.Add(parentTableId);

                            TimeBlockId.Add(i + 1);

                            emergencyDataList.Add(emergencyData);
                        }
                    }




                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = Constants.QUERY_SAVE_INTRA_STATE_DETAIL_DATA;
                        decimal[] NET = emergencyDataList.Select(el => el.NetSchedule).ToArray();
                        decimal[] DC = emergencyDataList.Select(el => el.DC).ToArray();
                        decimal[] RAMP_UP = emergencyDataList.Select(el => el.RampUp).ToArray();
                        decimal[] RAMP_DOWN = emergencyDataList.Select(el => el.RampDown).ToArray();
                        decimal[] TECH_MIN = emergencyDataList.Select(el => el.TechMin).ToArray();
                        decimal[] SCED_ON_BAR_OC_AMOUNT = emergencyDataList.Select(el => el.SCEDOnbarOCAmount).ToArray();
                        decimal[] SCED_ON_BAR_CC_AMOUNT = emergencyDataList.Select(el => el.SCEDOnbarCCAmount).ToArray();
                        string[] ACRONYM = emergencyDataList.Select(el => el.ACRONYM).ToArray();
                        int[] INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID = masterID.ToArray();
                        int[] TIME_BLOCK_ID = TimeBlockId.ToArray();
                        decimal[] TECH_MIN_PERCENT = emergencyDataList.Select(el => el.TECH_MIN_PERCENT).ToArray();


                        command.Parameters.Add(Constants.FIELD_NET, NET);
                        command.Parameters.Add(Constants.FIELD_DC, DC);
                        command.Parameters.Add(Constants.FIELD_RAMP_UP, RAMP_UP);
                        command.Parameters.Add(Constants.FIELD_RAMP_DOWN, RAMP_DOWN);
                        command.Parameters.Add(Constants.FIELD_TECH_MIN, TECH_MIN);
                        command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_ACRONYM, ACRONYM);
                        command.Parameters.Add(Constants.FIELD_INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID, INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID);
                        command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID, TIME_BLOCK_ID);
                        command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_SCED_ONBAR_CC_AMOUNT, SCED_ON_BAR_CC_AMOUNT);
                        command.Parameters.Add(Constants.FIELD_TRAS_SHORTFALL_SCED_ONBAR_OC_AMOUNT, SCED_ON_BAR_OC_AMOUNT);
                        command.Parameters.Add(Constants.FIELD_TECH_MIN_PERCENT, TECH_MIN_PERCENT);

                        command.ExecuteArray(emergencyDataList.Count);
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.Message + ":: " + e.StackTrace);
                throw e;
            }
            _logger.LogDebug($"Exited :{_methodName}");
        }

        public void DelsertGeneratorScheduleDataForSpinningReserve(int dateId,int timeBlockId)
        {
            _methodName = "DelsertGeneratorScheduleDataForSpinningReserve";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            var ustTime = DateTime.UtcNow;
            var istTime = DateFunctionalities.ConvertUTCToIST(ustTime);
            DateTime prevDate = istTime.AddDays(-1);
            int prevDateId = DateFunctionalities.getDateInNumberFormat(prevDate);
            int prevTimeBlockId = timeBlockId == 1 ? 96 :timeBlockId - 1;
            int rowcount = 0;
            try
            {
                using (OracleConnection connection = getConnection())
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_DELETE_SPINNING_RESERVE_SCHEDULE_DATA;
                            command.Parameters.Add(Constants.FIELD_DATE_ID, dateId);
                            command.Parameters.Add(Constants.FIELD_FROM_BLOCK_ID, timeBlockId);
                            command.ExecuteNonQuery();
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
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
                            command.CommandText = Constants.QUERY_INSERT_SPINNING_RESERVE_SCHEDULE_DATA;
                            command.Parameters.Add("DATE_ID", dateId);
                            command.Parameters.Add("FROM_BLOCK_ID", timeBlockId);

                            rowcount = command.ExecuteNonQuery();
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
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
                            command.CommandText = Constants.QUERY_UPDATE_SPINNING_RESERVE_SCHEDULE_DATA;
                            command.Parameters.Add("DATE_ID", timeBlockId == 1 ? prevDateId : dateId);
                            command.Parameters.Add("TIME_BLOCK_ID", prevTimeBlockId);

                            rowcount = command.ExecuteNonQuery();
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogInformation(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
            }
        }
    }
}
