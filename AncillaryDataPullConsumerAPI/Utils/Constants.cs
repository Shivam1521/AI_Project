using NOAR.INFRA.Enums;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AncillaryDataPullConsumerAPI.Utils
{
    public class Constants
    {
        #region Fileds Constants

        public static readonly string FIELD_ZERO_NOC_UPTO_DATE = "ZeroNOCUptoDate";
        public static readonly string FIELD_DAM_MW = "DAM_MW";
        #endregion

        #region Generic Constants
        public static readonly string PX_FILE_REPO_OBJ_CREATION = "Object creation request for PX File Upload Request Consumer Repo";
        public static readonly string POWER_EXCHANGE_REPO_OBJ_CREATION = "Object creation request for power exchange Request Consumer Repo";
        #endregion

        // TRAS Fields
        public static readonly string FIELD_ID = "ID";
        public static readonly string FIELD_DATE_ID = "DateId";
        public static readonly string FIELD_BLOCK_ID = "BlockId";
        public static readonly string FIELD_TRAS_TYPE = "TrasType";
        public static readonly string FIELD_PX_ID = "PXId";
        public static readonly string FIELD_TRAS_PORTFOLIO_ID = "TrasPortfolioId";
        public static readonly string FIELD_TRAS_PORTFOLIO_MASKED_ID = "TrasMaskedId";
        public static readonly string FIELD_NOAR_ID = "NoarId";
        public static readonly string FIELD_CLEARED_VOLUME = "ClearedVolume";
        public static readonly string FIELD_MCP = "MCPS";
        public static readonly string FIELD_PROCESS_TYPE = "ProcessType";
        public static readonly string FIELD_TRAS_REQ_MW = "ReqMW";
        public static readonly string FIELD_TRAS_STATUS = "Status";
        public static readonly string FIELD_CREATED_BY = "CreatedBy";
        public static readonly string FIELD_RTM_MASTER_ID = "RTMMasterId";
        public static readonly string FIELD_TRAS_REQ_MET = "TRASReqMet";
        public static readonly string FIELD_FROM_BLOCK_ID = "FromBlockId";
        public static readonly string FIELD_TO_BLOCK_ID = "ToBlockId";

        public static readonly string FIELD_TRAS_SHORTFALL_ACRONYM = "Acronym";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_ACRONYM = "DecDetAcronym";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_COMMENTS = "DecDetComments";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_DC_OFF_BAR = "DecDetOffBar";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_DC_ONBAR_FOR_SCHD = "DecDetOnBarForSchd";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR = "DecDetNormativeOnBar";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN = "DecDetRampDown";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP = "DecDetRampUp";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_REVISION_NO = "DecDetRevisionNo";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL = "DecDetSellerTotal"; 
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_ONBAR_INPUT = "DecDetSellerOnBarInput";
        public static readonly string FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN = "DecDetTechMin";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_EMERGENCY = "NetSchSumAsEmergency";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_SHORTFALL = "NetSchSumAsShortfall";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_HPX = "NetSchSumMbasDamHpx";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_IEX = "NetSchSumMbasDamIex";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_PXI = "NetSchSumMbasDamPxi";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_HPX = "NetSchSumMbasRtmHpx";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_IEX = "NetSchSumMbasRtmIex";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_PXI = "NetSchSumMbasRtmPxi";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL = "NetSchSumNetTotal";
        public static readonly string FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_SCED = "NetSchSumSced";
        public static readonly string FIELD_TRAS_SHORTFALL_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID = "RLDCGeneratorShorfallMasterId";
        public static readonly string FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID = "TimeBlockId";
        public static readonly string FIELD_TRAS_SHORTFALL_SCED_ONBAR_CC_AMOUNT = "SCED_ON_BAR_CC_AMOUNT";
        public static readonly string FIELD_TRAS_SHORTFALL_SCED_ONBAR_OC_AMOUNT = "SCED_ON_BAR_OC_AMOUNT";
        public static readonly string FIELD_TRAS_SHORTFALL_IS_INTRA_STATE = "IS_INTRA_STATE";

        public static readonly string FIELD_TRAS_MASTER_DATES = "Dates";
        public static readonly string FIELD_TRAS_MASTER_FULL_SCHD_REVISION_NO = "FullSchdRevNo";
        public static readonly string FIELD_TRAS_MASTER_SCHEDULE_REMARKS = "SchRemarks";
        public static readonly string FIELD_TRAS_MASTER_API_REMARKS = "ApiRemarks";
        public static readonly string FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME = "SchPublishedTime";
        public static readonly string FIELD_TRAS_MASTER_REVISION_NO = "RevNo";
        public static readonly string FIELD_TRAS_MASTER_SCHEDULE_REGION_ID = "RegId";
        public static readonly string FIELD_TRAS_MASTER_IS_ACTIVE = "IsActive";
        public static readonly string FIELD_TRAS_SHORTFALL_ARCHIVE_ID = "AchiveId";
        public static readonly string FIELD_TRAS_MASTER_ID = "MasterId";
        public static readonly string FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_TECH_MIN_REQ = "TechMinReq";
        public static readonly string FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_IS_EXCLUDED = "IsExcluded";
        public static readonly string FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_IS_OPEN_SUPPORT = "IsOpenSupport";

        public static readonly string BID_DATA_PORTFOLIO_HEADER = "NOAR_ID";
        public static readonly string BID_DATA_BLOCK_ID_HEADER = "Block_ID";
        public static readonly string BID_DATA_TIME_STAMP_HEADER = "Time_stamp";
        public static readonly string FIELD_TECH_MIN_PERCENT = "TECH_MIN_PERCENT";
        public static readonly string FIELD_CREATED_ON = "CREATED_ON";
        public static readonly string FIELD_INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID = "INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID";
        public static readonly string FIELD_NET = "NET";
        public static readonly string FIELD_DC = "DC";
        public static readonly string FIELD_RAMP_DOWN = "RAMP_DOWN";
        public static readonly string FIELD_RAMP_UP = "RAMP_UP";
        public static readonly string FIELD_TECH_MIN = "TECH_MIN";
        public static readonly string FIELD_DC_ONBAR_OC = "DC_ONBAR_OC";
        public static readonly string FIELD_DC_ONBAR_CC = "DC_ONBAR_CC";
        public static readonly string FIELD_DC_OFFBAR = "DC_OFFBAR";




        #region queries

        public static string QUERY_GET_RTM_PX_Ratio = @"select ratio as px_ratio from (
                                           select px_id,round((provisional_volume/sum(provisional_volume) over()),15) as ratio 
                                            from rtm_dashboard
                                            where date_id= {0} 
                                            and rtm_master_id = {1}) where px_id='{2}'";

        public static string QUERY_SAVE_CONGESTION_DATA = new StringBuilder()
            .Append("INSERT INTO PX_CONGESTION_DETAILS (DATE_ID, PX_FOR_ID, INJECTEE_DRAWEE_TYPE, TYPE, TIME_BLOCK, DEMANDED_MW, AVAILABLE_MW, CREATED_BY,PROCESS_TYPE, IS_FINAL) VALUES ( :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_FOR_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_INJECTEE_DRAWEE_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_TIME_BLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_DEMANDED_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_AVAILABLE_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_BY)
            .Append(", :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_IS_FINAL)
            .Append(" )")
            .ToString();

        public static string QUERY_SAVE_RTM_CONGESTION_DATA = new StringBuilder()
            .Append("INSERT INTO RTM_CONGESTION_DETAILS (DATE_ID, PX_FOR_ID, INJECTEE_DRAWEE_TYPE, TYPE, TIME_BLOCK, DEMANDED_MW, AVAILABLE_MW, CREATED_BY, IS_FINAL) VALUES ( :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_FOR_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_INJECTEE_DRAWEE_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_TIME_BLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_DEMANDED_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_AVAILABLE_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_BY)
            .Append(", :")
            .Append(UtilConstants.FIELD_IS_FINAL)
            .Append(" )")
            .ToString();

        public static string QUERY_DELETE_OLD_CONGESTION_DATA = new StringBuilder()
            .Append("DELETE FROM PX_CONGESTION_DETAILS WHERE DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND PROCESS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(" AND IS_FINAL = :")
            .Append(UtilConstants.FIELD_IS_FINAL).ToString();

        public static string QUERY_DELETE_OLD_RTM_CONGESTION_DATA = new StringBuilder()
            .Append("DELETE FROM RTM_CONGESTION_DETAILS WHERE DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND TIME_BLOCK >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" AND TIME_BLOCK <= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(" AND IS_FINAL = :")
            .Append(UtilConstants.FIELD_IS_FINAL).ToString();

        public static string QUERY_SAVE_ALLOCATION_DATA = new StringBuilder()
            .Append("UPDATE PX_TRANSACTION_DETAILS SET ALLOCATED_MW = :")
            .Append(UtilConstants.FIELD_ALLOCATED_MW)
            .Append(", MODIFIED_BY =:").Append(UtilConstants.FIELD_MODIFIED_BY).Append(" , MODIFIED_ON =:").Append(UtilConstants.FIELD_MODIFIED_ON)
            .Append(" WHERE ID = :")
            .Append(UtilConstants.FIELD_ID).ToString();

        public static string QUERY_SAVE_RTM_ALLOCATION_DATA = new StringBuilder()
            .Append("UPDATE RTM_TRANSACTION_DETAILS SET ALLOCATED_MW = :")
            .Append(UtilConstants.FIELD_ALLOCATED_MW)
            .Append(", MODIFIED_BY =:").Append(UtilConstants.FIELD_MODIFIED_BY).Append(" , MODIFIED_ON =:").Append(UtilConstants.FIELD_MODIFIED_ON)
            .Append(" WHERE ID = :")
            .Append(UtilConstants.FIELD_ID).ToString();
        public static string QUERY_UNCONGESTED_ALLOCATION_DATA_REGION_IMPORT = @"
                merge into px_transaction_details tx
                using 
                	(
                		select  upload_details_id,time_block,px_for_id,injectee_drawee_type,upload_date,px_id,ratio,total,mw,reversemw,
				px_diff,total_px_diff_for_a_block,diff,extened_atc_margin,(extened_atc_margin - total_px_diff_for_a_block) as available_mw,
				px_wise_mw      
			from
			(
				select 	t.upload_details_id, t.time_block,d.px_for_id,d.injectee_drawee_type,d.upload_date,d.px_id,dx.ratio as ratio,total,
						t.mw,reversemw,
						case when (t.mw-reversemw) > 0 then (t.mw-reversemw) else 0 end as px_diff,
						sum(case when (t.mw-reversemw) > 0 then (t.mw-reversemw) else 0 end) over(partition by d.upload_date||t.time_block||d.px_for_id) as total_px_diff_for_a_block,
						diff, 
						extened_atc_margin,available_mw,
						case when (t.mw-reversemw)>0 then (t.mw-reversemw) else 0 end  as px_wise_mw
                  from	px_transaction_details t 
                  inner join px_daily_upload_details d
				  on t.upload_details_id = d.id and d.is_active = 1 and d.type = 1 
                  and d.upload_date = {0} and d.process_type = {1}  and injectee_drawee_type= 2
				  join  (
							select	px_id,provisional_umcv,
									(provisional_umcv/sum(provisional_umcv)over()) as ratio
							  from  dam_dashboard_px 
							 where  date_id = {0}
							   and  process_type = {1}
						) dx
					on dx.px_id=d.px_id
				  join  (select	t.time_block,d.px_id,d.px_for_id,d.injectee_drawee_type,d.upload_date,t.mw as reversemw
						   from	px_daily_upload_details d
						  inner join px_transaction_details t 
						   on t.upload_details_id = d.id and d.is_active = 1 and d.type = 1 
						   and d.upload_date = {0} and d.process_type = {1}  and d.injectee_drawee_type=1 
						) r1 
					on 	t.time_block=r1.time_block and d.px_for_id=r1.px_for_id and d.px_id=r1.px_id
				  join  (select * 
						   from 
								(select	x.*,m.extened_atc_margin,
										case when x.diff>0 then (extened_atc_margin-diff) else extened_atc_margin end as available_mw
								   from 
										(select t.*,r.total as reverse,case when (t.total - r.total) > 0 then (t.total - r.total) else 0 end as diff 
										   from 
												(select t.time_block,d.px_for_id,d.injectee_drawee_type,d.upload_date,sum(t.mw) as total
												   from px_daily_upload_details d
												  inner join px_transaction_details t 
													 on t.upload_details_id = d.id and d.is_active = 1 and d.type = 1 
													and d.upload_date = {0} and d.process_type = {1}  and d.injectee_drawee_type=2 
												  group by t.time_block,d.px_for_id,d.injectee_drawee_type,d.upload_date
												) t
											join 
												(select	t.time_block,d.px_for_id,d.injectee_drawee_type,d.upload_date,sum(t.mw) as total
												   from px_daily_upload_details d
												  inner join px_transaction_details t 
													 on t.upload_details_id = d.id and d.is_active = 1 and d.type = 1 
													and d.upload_date = {0} and d.process_type = {1}  and d.injectee_drawee_type=1 
												  group by t.time_block,d.px_for_id,d.injectee_drawee_type,d.upload_date
												) r 
											  on t.time_block=r.time_block and t.px_for_id=r.px_for_id 
										) x
										join path_mapping inj 
										  on inj.noar_region_or_state_id=x.px_for_id  and noar_region_or_state_type=1
										join wbes_margin_dam m 
										  on m.date_id=x.upload_date and m.time_block=x.time_block and m.link_path_id=inj.wbes_import_id and is_link=0 and m.process_type = {1}
									   where diff<=extened_atc_margin
								)
						) s
						on t.time_block=s.time_block and d.px_for_id=s.px_for_id and d.injectee_drawee_type =s.injectee_drawee_type 
			        )
                	) tx2 
                    on (tx.upload_details_id=tx2.upload_details_id and tx.time_block=tx2.time_block)
                	when matched then update set 
                	tx.allocated_mw= px_wise_mw+tx2.available_mw*tx2.ratio
                ";
        public static string QUERY_UNCONGESTED_ALLOCATION_DATA_REGION_EXPORT = @"
                Merge into px_transaction_details tx
                using (
                select  upload_details_id,time_block,px_for_id,injectee_drawee_type,upload_date,px_id,ratio,total,mw,reversemw,
				px_diff,total_px_diff_for_a_block,diff,extened_atc_margin,(extened_atc_margin - total_px_diff_for_a_block) as available_mw,
				px_wise_mw      
			from
			(
                select t.upload_details_id, T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date,D.px_id,dx.ratio as ratio,total,
                t.mw,reversemw,case when (t.mw-reversemw) > 0 then (t.mw-reversemw) else 0 end as px_diff,
                sum(case when (t.mw-reversemw) > 0 then (t.mw-reversemw) else 0 end) over(partition by d.upload_date||t.time_block||d.px_for_id) as total_px_diff_for_a_block,
                diff, extened_atc_margin,
                available_mw,
                case when (t.mw-reversemw)>0 then (t.mw-reversemw) else 0 end as px_wise_mw
                from
                px_transaction_details T inner join px_daily_upload_details D
                on T.upload_details_id = D.id and D.is_active = 1 and D.type = 1 and D.upload_date = {0} and D.process_type = {1}  and injectee_drawee_type=1
                join (select px_id,(provisional_umcv/sum(provisional_umcv)over()) as ratio from dam_dashboard_px where date_id={0} and  process_type = {1}) dx
                on dx.px_id=D.px_id

                join 
                (
                select T.time_block,D.px_id,D.px_for_id,D.injectee_drawee_type,d.upload_date,t.mw as reversemw
                from px_daily_upload_details D
                inner join px_transaction_details T on T.upload_details_id = D.id and D.is_active = 1 and D.type = 1 and D.upload_date = {0} and D.process_type = {1}  and D.injectee_drawee_type=2 ) r1 
                on t.time_block=r1.time_block and D.px_for_id=r1.px_for_id and D.Px_ID=r1.px_id

                join (select * from (
                select x.*,m.EXTENED_ATC_MARGIN,
                case when x.diff>0 then (EXTENED_ATC_MARGIN-diff) else EXTENED_ATC_MARGIN end as available_mw
                from (
                select t.*,r.total as reverse, case when (t.total - r.total) > 0 then (t.total - r.total) else 0 end as diff from (
                select T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date,sum(t.mw) as total
                from px_daily_upload_details D
                inner join px_transaction_details T on T.upload_details_id = D.id and D.is_active = 1 and D.type = 1 and D.upload_date = {0} and D.process_type = {1}  and D.injectee_drawee_type=1 
                group by T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date) t
                join 
                (
                select T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date,sum(t.mw) as total
                from px_daily_upload_details D
                inner join px_transaction_details T on T.upload_details_id = D.id and D.is_active = 1 and D.type = 1 and D.upload_date = {0} and D.process_type = {1}  and D.injectee_drawee_type=2 
                group by T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date) r 
                on t.time_block=r.time_block and t.px_for_id=r.px_for_id ) x
                join path_mapping inj on inj.Noar_region_or_state_id=x.px_for_id  and NOAR_REGION_OR_STATE_TYPE=1
                join wbes_margin_dam m on m.date_id=x.upload_date and m.time_block=x.time_block and m.link_path_id=inj.wbes_export_id and is_link=0 and m.process_type = {1}
                where diff<=extened_atc_margin)
                ) s
                on T.time_block=s.time_block and D.px_for_id=s.Px_for_id and D.Injectee_drawee_type =s.Injectee_drawee_type
                ) ) tx2 
                on (tx.upload_details_id=tx2.upload_details_id and tx.time_block=tx2.time_block )
                WHEN MATCHED THEN UPDATE SET 
                tx.allocated_mw= px_wise_mw+tx2.available_mw*tx2.ratio
                ";

        public static string QUERY_UNCONGESTED_ALLOCATION_DATA_Corridor = @"
            Merge into px_transaction_details tx
            using (
            select t.upload_details_id, T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date,D.px_id,dx.ratio as ratio,total, extened_atc_margin,available_mw
            from
            px_transaction_details T inner join px_daily_upload_details D
            on T.upload_details_id = D.id and D.is_active = 1 and D.type = 2 and D.upload_date = {0} and D.process_type = {1}  and injectee_drawee_type=0 
            join (select px_id,(provisional_umcv/sum(provisional_umcv)over()) as ratio from dam_dashboard_px where date_id={0}  and  process_type = {1}) dx
            on dx.px_id=D.px_id
            join (select * from (

            select x.*,m.EXTENED_ATC_MARGIN,
            case when x.total>0 then (EXTENED_ATC_MARGIN-total) else EXTENED_ATC_MARGIN end as available_mw
            from (
            select t.* from (
            select T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date,sum(t.mw) as total
            from px_daily_upload_details D
            inner join px_transaction_details T on T.upload_details_id = D.id and D.is_active = 1 and D.type = 2 and D.upload_date = {0} and D.process_type = {1}  and D.injectee_drawee_type=0 
            group by T.time_block,D.px_for_id,D.injectee_drawee_type,d.upload_date) t ) x
            join Corridors inj on inj.id=x.px_for_id
            join wbes_margin_dam m on m.date_id=x.upload_date and m.time_block=x.time_block and m.link_path_id=inj.wbes_corridor_id and is_link=1  and  m.process_type = {1}
            where total<extened_atc_margin)

            ) s
            on T.time_block=s.time_block and D.px_for_id=s.Px_for_id and D.Injectee_drawee_type =s.Injectee_drawee_type ) tx2 
            on (tx.upload_details_id=tx2.upload_details_id and tx.time_block=tx2.time_block )
            WHEN MATCHED THEN UPDATE SET 
            tx.allocated_mw= tx.mw+tx2.available_mw*tx2.ratio
         ";
        public static string QUERY_SAVE_UNCONGESTED_ALLOCATION_DATA = new StringBuilder()
            .Append("update	px_transaction_details trn set 	trn.allocated_mw = trn.mw, trn.MODIFIED_BY = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY).Append(" , trn.MODIFIED_ON =:").Append(UtilConstants.FIELD_MODIFIED_ON)
            .Append(" where	trn.id	IN	(")
            .Append(" SELECT id FROM ( SELECT b.id as ID,a.upload_date,a.px_for_id,a.injectee_drawee_type,a.type,b.time_block FROM")
            .Append(" PX_DAILY_UPLOAD_DETAILS A INNER JOIN PX_TRANSACTION_DETAILS B ON A.ID = B.UPLOAD_DETAILS_ID AND A.IS_ACTIVE = 1 AND A.UPLOAD_DATE = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" AND A.PROCESS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(" MINUS")
            .Append(" SELECT b.id,a.upload_date,a.px_for_id,a.injectee_drawee_type,a.type,b.time_block FROM")
            .Append(" PX_DAILY_UPLOAD_DETAILS A INNER JOIN PX_TRANSACTION_DETAILS B ON A.ID = B.UPLOAD_DETAILS_ID and a.is_Active = 1")
            .Append(" INNER JOIN PX_CONGESTION_DETAILS C ON A.UPLOAD_DATE = C.DATE_ID AND A.PX_FOR_ID = C.PX_FOR_ID AND A.INJECTEE_DRAWEE_TYPE = C.INJECTEE_DRAWEE_TYPE")
            .Append(" AND A.TYPE = C.TYPE AND B.TIME_BLOCK = C.TIME_BLOCK AND A.PROCESS_TYPE = C.PROCESS_TYPE AND C.DATE_ID = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" AND C.PROCESS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(" ) )").ToString();


        public static string QUERY_UPDATE_NOC_AVAILABLE_DATA_FOR_DAM = new StringBuilder()
            .Append("merge into  noc_approved a  using (select    a.upload_date,u.utility_id as utility_id,a.injectee_drawee_type as mw_type,")
            .Append(" b.time_block,a.is_re_util,a.re_category_id, sum(b.mw) as mw from     px_entity_wise_daily_data a ")
            .Append("  inner     join px_entity_wise_transaction_data b  on     a.id = b.upload_details_id and     a.upload_date =  :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" and     is_active = 1 and     b.mw >= 0 ")
            .Append(" inner join (select utility_id,orig_utility_id from utilities where is_active = 1 and rejected = 0) u on u.orig_utility_id = a.px_for_id ")
            .Append(" group  by a.upload_date,u.utility_id,a.injectee_drawee_type,b.time_block,a.is_re_util,a.re_category_id")
            .Append(")b on ( a.util_id = b.utility_id  and a.mw_type = b.mw_type  ")
            .Append(" and a.timeblock = b.time_block  and    a.is_source_re = b.is_re_util and    a.re_category_id = b.re_category_id and a.date_id = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" ) when matched then update  set a.available_mw = a.available_mw - b.mw,a.dam_mw = a.dam_mw + b.mw ")
            .Append(" where    a.available_mw >= b.mw")
            .ToString();

        public static string QUERY_UPDATE_NOC_AVAILABLE_DATA_FOR_RTM = new StringBuilder()
            .Append("merge into  noc_approved a using (select a.upload_date,a.px_for_id as utility_id,a.injectee_drawee_type as mw_type,b.time_block,sum(b.scheduled_mw) as scheduled_mw")
            .Append(" from rtm_daily_upload_details a inner join rtm_transaction_details b on a.id = b.upload_details_id WHERE a.upload_date = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" and a.type = 3 and is_active = 1 and b.scheduled_mw > 0 and a.is_processed = 0")
            .Append(" and b.time_block >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" and b.time_block <= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(" group by a.upload_date,a.px_for_id,a.injectee_drawee_type,b.time_block) b on")
            .Append(" (a.date_id = b.upload_date and a.util_id = b.utility_id  and a.mw_type = b.mw_type and a.timeblock = b.time_block)")
            .Append(" when matched then UPDATE set a.available_mw = a.available_mw - b.scheduled_mw").ToString();

        public static string QUERY_UPDATE_AVAILABLE_NOC_FOR_DAM = new StringBuilder()
            .Append("UPDATE NOC_APPROVED SET AVAILABLE_MW = :").Append(UtilConstants.FIELD_AVAILABLE_MW)
            .Append(", DAM_MW = :").Append(FIELD_DAM_MW)
            .Append(" WHERE UTIL_ID =  :").Append(UtilConstants.FIELD_UTIL_ID)
            .Append(" AND DATE_ID = :").Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND MW_TYPE = :").Append(UtilConstants.FIELD_MW_TYPE)
            .Append(" AND TIMEBLOCK = :").Append(UtilConstants.FIELD_TIME_BLOCK)
            .Append(" AND RE_CATEGORY_ID = :").Append(UtilConstants.FIELD_RE_CATEGORY_ID)
            .Append(" AND IS_HP_DAM_ENABLED = :").Append(UtilConstants.FIELD_IS_HP_DAM_ENABLED)//HP-DAM changes
            .ToString();
        public static string QUERY_UPDATE_AVAILABLE_NOC_FOR_RTM = new StringBuilder()
           .Append("UPDATE NOC_APPROVED SET AVAILABLE_MW = :").Append(UtilConstants.FIELD_AVAILABLE_MW)
           .Append(", RTM_MW = :").Append(FIELD_DAM_MW)
           .Append(" WHERE UTIL_ID =  :").Append(UtilConstants.FIELD_UTIL_ID)
           .Append(" AND DATE_ID = :").Append(UtilConstants.FIELD_DATE_ID)
           .Append(" AND MW_TYPE = :").Append(UtilConstants.FIELD_MW_TYPE)
           .Append(" AND TIMEBLOCK = :").Append(UtilConstants.FIELD_TIME_BLOCK)
           .Append(" AND RE_CATEGORY_ID = :").Append(UtilConstants.FIELD_RE_CATEGORY_ID)
           .ToString();

        public static string QUERY_VALIDATE_AND_SAVE_RTM_FINAL_DATA = new StringBuilder()
            .Append("update	rtm_transaction_details  set	scheduled_mw = allocated_mw, modified_by = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(" ,modified_on	= sys_extract_utc(systimestamp) where 	scheduled_mw = -1 and 	upload_details_id in")
            .Append(" (select	id from	rtm_daily_upload_details where 	px_id in (")
            .Append(" (select	distinct a.px_id from	rtm_daily_upload_details a inner  join rtm_transaction_details b on  a.id = b.upload_details_id and a.upload_date = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" and  a.is_active = 1  and b.time_block >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" and 	b.time_block <= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(" ) minus")
            .Append(" (select	distinct a.px_id from 	rtm_daily_upload_details a  inner  join rtm_transaction_details b on 	a.id = b.upload_details_id and a.upload_date = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append("  and 	a.is_active = 1 and b.time_block >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" and 	b.time_block <= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(" and b.allocated_mw < b.mw) )")
            .Append(" and  time_block >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" and  time_block >= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(" )").ToString();

        public static string QUERY_MARK_FINAL_DAM_DATA_PROCESSED = new StringBuilder()
            .Append("UPDATE PX_DAILY_UPLOAD_DETAILS SET IS_PROCESSED = 1, modified_by = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(", modified_on	= sys_extract_utc(systimestamp) WHERE ID IN")
            .Append(" (SELECT D.ID FROM PX_DAILY_UPLOAD_DETAILS D INNER JOIN PX_TRANSACTION_DETAILS T ON D.ID = T.UPLOAD_DETAILS_ID WHERE D.PX_ID = :")
            .Append(UtilConstants.FIELD_PX_ID)
            .Append(" AND D.IS_ACTIVE = 1 AND D.UPLOAD_DATE = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" AND D.PROCESS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append("  AND D.IS_PROCESSED = 0 AND T.SCHEDULED_MW > -1)").ToString();

        public static string QUERY_MARK_FINAL_RTM_DATA_PROCESSED = new StringBuilder()
            .Append("UPDATE RTM_DAILY_UPLOAD_DETAILS SET IS_PROCESSED = 1, modified_by = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(", modified_on	= sys_extract_utc(systimestamp) WHERE ID IN")
            .Append(" (SELECT D.ID FROM RTM_DAILY_UPLOAD_DETAILS D INNER JOIN RTM_TRANSACTION_DETAILS T ON D.ID = T.UPLOAD_DETAILS_ID WHERE D.IS_ACTIVE = 1 AND D.UPLOAD_DATE = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" AND T.TIME_BLOCK >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" AND T.TIME_BLOCK <= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(" AND T.SCHEDULED_MW > -1 AND D.IS_PROCESSED = 0)").ToString();

        public static string QUERY_SAVE_COLLETIVE_NOC_VIOLATION_DATA = new StringBuilder()
            .Append(" INSERT INTO NOC_VIOLATION_COLLECTIVE (UTILITY_ID, INJECTEE_DRAWEE_TYPE, DATE_ID, MODIFIED_BY, MODIFIED_ON, PROCESS_TYPE, IS_FINAL,RTM_MASTER_ID) ")
            .Append(" values ( :")
            .Append(UtilConstants.FIELD_UTILITY_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_INJECTEE_DRAWEE_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(", :")
            .Append(UtilConstants.FIELD_MODIFIED_ON)
            .Append(", :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_PROVISIONAL_STATUS)
            .Append(", :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .Append(")")
            .Append(" RETURNING ID INTO ")
            .Append(":")
            .Append(UtilConstants.FIELD_ID)
            .ToString();

        public static string QUERY_SAVE_NOC_VIOLATION_DETAILS = new StringBuilder()
            .Append(" INSERT INTO NOC_VIOLATION_DETAILS (NOC_VIOLATION_COLLECTIVE_ID, TIME_BLOCK, NOC_APPROVED_MW, MW_REQUESTED,RE_CATEGORY_ID) ")
            .Append(" values ( :")
            .Append(UtilConstants.FIELD_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_TIME_BLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_ALLOCATED_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_DEMANDED_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_RE_CATEGORY_ID)
            .Append(")")
            .ToString();

        public static string QUERY_INSERT_DAM_TIMELINE_EXCEPTION = new StringBuilder()
            .Append(" INSERT INTO DAM_TIMELINE_EXTENSION (ACTIVITY_ID,DATE_ID,FROM_TIME,TO_TIME,MODIFIED_BY,REVISION_NO,COMMENTS) VALUES( :")
            .Append(UtilConstants.FIELD_ACTIVITY_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(", :")
            .Append(UtilConstants.FIELD_REVISION)
            .Append(", :")
            .Append(UtilConstants.FIELD_COMMENTS)
            .Append(" )")
            .ToString();

        public static string QUERY_GET_DAM_TIMELINE_REVISION = new StringBuilder()
            .Append("SELECT MAX(REVISION_NO) AS REVISION FROM DAM_TIMELINE_EXTENSION WHERE ")
            .Append(" ACTIVITY_ID = :")
            .Append(UtilConstants.FIELD_ACTIVITY_ID)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .ToString();

        public static string QUERY_GET_RTM_TIMELINE_EXCEPTION_EXISTS = new StringBuilder()
            .Append("SELECT COUNT(1) FROM RTM_MASTER_EXCEPTION WHERE ")
            .Append(" RTM_MASTER_ID = :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .ToString();

        public static string QUERY_GET_RTM_TIMELINE_MASTER_BY_ID = new StringBuilder()
            .Append("SELECT ID,REQ_FOR_START,REQ_FOR_END,PUSH_DATA_START,PUSH_DATA_END,MARGIN_CHECK_START,MARGIN_CHECK_END,PUSH_SCHEDULING_START,PUSH_SCHEDULING_END ")
            .Append(" FROM RTM_MASTER WHERE ID = :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .ToString();

        public static string QUERY_INSERT_RTM_TIMELINE_MASTER_EXCEPTION = new StringBuilder()
            .Append("INSERT INTO RTM_MASTER_EXCEPTION (RTM_MASTER_ID,DATE_ID,PUSH_DATA_START,PUSH_DATA_END,MARGIN_CHECK_START,MARGIN_CHECK_END,PUSH_SCHEDULING_START,PUSH_SCHEDULING_END,MODIFIED_BY)")
            .Append(" VALUES( :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_PUSH_DATA_START)
            .Append(", :")
            .Append(UtilConstants.FIELD_PUSH_DATA_END)
            .Append(", :")
            .Append(UtilConstants.FIELD_MARGIN_CHECK_START)
            .Append(", :")
            .Append(UtilConstants.FIELD_MARGIN_CHECK_END)
            .Append(", :")
            .Append(UtilConstants.FIELD_PUSH_SCHEDULING_START)
            .Append(", :")
            .Append(UtilConstants.FIELD_PUSH_SCHEDULING_END)
            .Append(", :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(")")
            .ToString();

        public static string QUERY_UPDATE_RTM_TIMELINE_MASTER_EXCEPTION = new StringBuilder()
           .Append("UPDATE RTM_MASTER_EXCEPTION SET PUSH_DATA_START = :")
            .Append(UtilConstants.FIELD_PUSH_DATA_START)
            .Append(" , PUSH_DATA_END = :")
            .Append(UtilConstants.FIELD_PUSH_DATA_END)
            .Append(" , MARGIN_CHECK_START = :")
            .Append(UtilConstants.FIELD_MARGIN_CHECK_START)
            .Append(" , MARGIN_CHECK_END = :")
            .Append(UtilConstants.FIELD_MARGIN_CHECK_END)
            .Append(" , PUSH_SCHEDULING_START = :")
            .Append(UtilConstants.FIELD_PUSH_SCHEDULING_START)
            .Append(" , PUSH_SCHEDULING_END = :")
            .Append(UtilConstants.FIELD_PUSH_SCHEDULING_END)
            .Append(" , MODIFIED_BY = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(" WHERE RTM_MASTER_ID = :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
           .ToString();

        public static string QUERY_INSERT_DAM_ADD_MARGIN = new StringBuilder()
            .Append("INSERT INTO DAM_ADD_MARGIN (ELEMENT_ID,PROCESS_TYPE,ELEMENT_TYPE,DATE_ID,TIME_BLOCK_ID,EXTRA_MARGIN,MARGIN_TYPE,CREATED_BY)")
            .Append("  VALUES ( :")
            .Append(UtilConstants.FIELD_ELEMENT_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_ELEMENT_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_TIME_BLOCK_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_EXTRA_MARGIN)
            .Append(", :")
            .Append(UtilConstants.FIELD_MARGIN_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_BY)
            .Append(")")
            .ToString();

        public static string QUERY_GET_DAM_MARGIN_DATA = new StringBuilder()
            .Append("SELECT COUNT(1) FROM DAM_ADD_MARGIN ")
            .Append(" WHERE ELEMENT_ID = :")
            .Append(UtilConstants.FIELD_ELEMENT_ID)
            .Append(" AND ELEMENT_TYPE = :")
            .Append(UtilConstants.FIELD_ELEMENT_TYPE)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND TIME_BLOCK_ID = :")
            .Append(UtilConstants.FIELD_TIME_BLOCK_ID)
            .Append(" AND MARGIN_TYPE = :")
            .Append(UtilConstants.FIELD_MARGIN_TYPE)
            .ToString();

        public static string QUERY_UPDATE_DAM_ADM_MARGIN = new StringBuilder()
            .Append("UPDATE DAM_ADD_MARGIN SET EXTRA_MARGIN = :")
            .Append(UtilConstants.FIELD_EXTRA_MARGIN)
            .Append(" , MODIFIED_BY = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY)
            .Append(", MODIFIED_ON = :")
            .Append(UtilConstants.FIELD_MODIFIED_ON)
            .Append(" WHERE ELEMENT_ID = :")
            .Append(UtilConstants.FIELD_ELEMENT_ID)
            .Append(" AND ELEMENT_TYPE = :")
            .Append(UtilConstants.FIELD_ELEMENT_TYPE)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND TIME_BLOCK_ID = :")
            .Append(UtilConstants.FIELD_TIME_BLOCK_ID)
            .Append(" AND MARGIN_TYPE = :")
            .Append(UtilConstants.FIELD_MARGIN_TYPE)
            .ToString();

        public static string QUERY_UPDATE_WBES_DAM_MARGIN = new StringBuilder()
            .Append("UPDATE WBES_MARGIN_DAM SET EXTENED_ATC_MARGIN = :")
            .Append(UtilConstants.FIELD_EXTRA_MARGIN)
            .Append(" WHERE TIME_BLOCK = :")
            .Append(UtilConstants.FIELD_TIME_BLOCK_ID)
            .Append(" AND IS_LINK = :")
            .Append(UtilConstants.WBES_MARGIN_DATA_IS_LINK)
            .Append(" AND LINK_PATH_ID = :")
            .Append(UtilConstants.WBES_MARGIN_DATA_LINK_PATH_ID)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND REVISION_NO = (select max(revision_no) from wbes_margin_dam ")
            .Append(" WHERE TIME_BLOCK = :")
            .Append(UtilConstants.FIELD_TIME_BLOCK_ID)
            .Append(" AND IS_LINK = :")
            .Append(UtilConstants.WBES_MARGIN_DATA_IS_LINK)
            .Append(" AND LINK_PATH_ID = :")
            .Append(UtilConstants.WBES_MARGIN_DATA_LINK_PATH_ID)
            .Append(" AND DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" )")
            .ToString();
        public static string QUERY_UPDATE_NOC_VIOLATION_ZERO_UPDATE = new StringBuilder()
            .Append(" UPDATE NOC_VIOLATION_COLLECTIVE SET ZERO_NOC_FROM_DATE =:").Append(UtilConstants.FIELD_FROM_DATE)
            .Append(" ,ZERO_NOC_TO_DATE =:").Append(UtilConstants.FIELD_TO_DATE)
            .Append(" ,ZERO_NOC_FROM_BLOCK=:").Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" ,ZERO_NOC_TO_BLOCK=:").Append(UtilConstants.FIELD_TO_BLOCK)            
            .Append(" WHERE ID =:").Append(UtilConstants.FIELD_ID).ToString();
        public static string QUERY_UPDATE_AVAILABLE_NOC_DEBARRED = new StringBuilder()
           .Append(" UPDATE NOC_APPROVED SET AVAILABLE_MW = 0,FINAL_MW = AVAILABLE_MW, IS_MANUALLY_DEBARRED = 1 WHERE (UTIL_ID ,MW_TYPE)=")
           .Append(" (SELECT UTILITY_ID,injectee_drawee_type FROM NOC_VIOLATION_COLLECTIVE WHERE ID=:").Append(UtilConstants.FIELD_ID)
           .Append(" )").ToString();
        public static string QUERY_UPDATE_AVAILABLE_NOC_DEBARRED_REVERT = new StringBuilder()
           .Append(" UPDATE NOC_APPROVED SET AVAILABLE_MW = FINAL_MW, IS_MANUALLY_DEBARRED = 0 WHERE (UTIL_ID ,MW_TYPE)=")
           .Append(" (SELECT UTILITY_ID,injectee_drawee_type FROM NOC_VIOLATION_COLLECTIVE WHERE ID=:").Append(UtilConstants.FIELD_ID)
           .Append(" )").ToString();
        public static string QUERY_GET_NOC_UPDATE_MAIL_DATE = new StringBuilder()
            .Append(" SELECT NVC.UTILITY_ID,NVC.ZERO_NOC_UPTO_DATE,U.EMAIL, NVL(UT.ORIGINATED_FROM_GOAR,0) ORIGINATED_FROM_GOAR FROM NOC_VIOLATION_COLLECTIVE NVC INNER JOIN USERS U ON NVC.UTILITY_ID = U.ENTITY_ID")
            .Append(" LEFT OUTER JOIN UTILITIES UT ON UT.UTILITY_ID = NVC.UTILITY_ID and UT.IS_ACTIVE = 1 ")
            .Append(" WHERE NVC.ID =:").Append(UtilConstants.FIELD_ID).ToString();

        public static string QUERY_GET_DAM_ACTIVITY_DESCRIPTION = new StringBuilder()
           .Append("SELECT ACTIVITY_ID, ACTIVITY_DESCRIPTION FROM DAM_TIMELINES ")
           .ToString();

        public static string QUERY_DELETE_OLD_NOC_VIOLATED_DATA = new StringBuilder()
           .Append("DELETE FROM  NOC_VIOLATION_COLLECTIVE WHERE DATE_ID =:")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND PROCESS_TYPE =:")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(" AND IS_FINAL =:")
            .Append(UtilConstants.FIELD_PX_PROVISIONAL_STATUS)
           .ToString();

        public static string QUERY_DELETE_OLD_BID_AREA_ALLOCATION_DATA = new StringBuilder()
         .Append("DELETE FROM  PX_ALLOCATED_MARGIN WHERE UPLOAD_DATE =:")
          .Append(UtilConstants.FIELD_DATE_ID)
          .Append(" AND PROCESS_TYPE =:")
          .Append(UtilConstants.FIELD_PROCESS_TYPE)
         .ToString();
        public static string QUERY_DELETE_OLD_RTM_BID_AREA_ALLOCATION_DATA = new StringBuilder()
        .Append("DELETE FROM  RTM_ALLOCATED_MARGIN WHERE UPLOAD_DATE =:")
         .Append(UtilConstants.FIELD_DATE_ID)
         .Append(" AND RTM_MASTER_ID =:")
         .Append(UtilConstants.FIELD_RTM_MASTER_ID)
        .ToString();
        public static string QUERY_UPDATE_RTM_NEGATIVE_ALLOCATION_DATA = new StringBuilder()
        .Append("UPDATE RTM_ALLOCATED_MARGIN SET ALLOCATED_MARGIN = 0 WHERE ALLOCATED_MARGIN < 0 AND UPLOAD_DATE =:")
         .Append(UtilConstants.FIELD_DATE_ID)
         .Append(" AND RTM_MASTER_ID =:")
         .Append(UtilConstants.FIELD_RTM_MASTER_ID)
        .ToString();
        public static string CLAUSE_NOC_RTM_MASTER_ID = new StringBuilder()
            .Append(" AND RTM_MASTER_ID = :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .ToString();

        public static string QUERY_GET_BIDAREA_DEMANDED_MW = @"
           select  time_block,px_for_id as Bid_Area,px_id,injectee_drawee_type,upload_date,sum(mw) as DEMANDED_MARGIN
			  from
					(
						select  a.upload_date,to_char(nvl(a.px_id,0)) as px_id,to_char(nvl(c.id,0)) as px_for_id,a.injectee_drawee_type,4 as type,b.time_block,nvl(b.mw,0) as mw
						  from  px_daily_upload_details a 
						 inner	join px_transaction_details b  
							on 	a.id = b.upload_details_id and a.is_active = 1 and a.upload_date = {0} and a.process_type = {1} and a.type = 3
						  left 	join px_code_entity_mapping_sequence u on a.px_for_id = u.orig_utility_id
						  left 	join bid_area c on c.short_name = u.bid_area and c.is_active=1 and c.atc_marg_calc_inc = 1 
					)
			 where  px_for_id > 0 
			group by	upload_date,px_id,px_for_id,injectee_drawee_type,type,time_block
			order by    upload_date,px_id,px_for_id,injectee_drawee_type,type,time_block";

        public static string QUERY_GET_BID_AREA_RTM_DEMANDED_MW = new StringBuilder()
           .Append("select D.Upload_date as upload_date,D.px_for_id as corridor_id,D.injectee_drawee_type,T.time_block,nvl(c.id,0) as Bid_Area,sum(T.MW) as demanded_margin ")
           .Append(" from rtm_transaction_details T inner join rtm_daily_upload_details D on T.upload_details_id = D.id and D.is_active = 1")
           .Append(" left Join px_code_entity_mapping_sequence U on U.orig_utility_id = D.px_for_id")
             .Append(" left join bid_area c on c.short_name = u.bid_area and c.is_active=1 and c.atc_marg_calc_inc = 1")
           .Append(" where D.type = 3 ")
           .Append(" and D.upload_date = :")
           .Append(UtilConstants.CURTAILMENT_DATE_ID)
           .Append(" and T.TIME_BLOCK >= :")
            .Append(UtilConstants.FIELD_FROM_BLOCK)
            .Append(" and T.TIME_BLOCK <= :")
            .Append(UtilConstants.FIELD_TO_BLOCK)
           .Append("  group by upload_date,px_for_id,injectee_drawee_type,time_block,c.id")
           .Append(" order by upload_date,px_for_id,injectee_drawee_type,time_block,c.id")
           .ToString();

        public static string QUERY_GET_BIDAREA_DEMANDED_MW_BY_PXID = @"
            select  time_block,px_for_id as Bid_Area,px_id as CORRIDOR_ID,injectee_drawee_type,upload_date,sum(mw) as DEMANDED_MARGIN
			  from
					(
						select  a.upload_date,to_char(nvl(c.id,0)) as px_id,to_char(nvl(c.id,0)) as px_for_id,a.injectee_drawee_type,4 as type,b.time_block,nvl(b.mw,0) as mw
						  from  px_daily_upload_details a 
						 inner	join px_transaction_details b  
							on 	a.id = b.upload_details_id and a.is_active = 1 and a.upload_date = {0} and a.process_type = {1} and a.type = 3 and a.px_id = '{2}' 
						  left 	join px_code_entity_mapping_sequence u on a.px_for_id = u.orig_utility_id  
						  left 	join bid_area c on c.short_name = u.bid_area and c.is_active=1 and c.atc_marg_calc_inc = 1 
					)
			 where  px_for_id > 0 
			group by	upload_date,px_id,px_for_id,injectee_drawee_type,type,time_block
			order by    upload_date,px_id,px_for_id,injectee_drawee_type,type,time_block";

        public static string QUERY_GET_BID_AREA_RTM_DEMANDED_MW_PX_ID = new StringBuilder()
          .Append("select D.Upload_date as upload_date,D.px_for_id as corridor_id,D.injectee_drawee_type,T.time_block,nvl(c.id,0) as Bid_Area,T.MW as demanded_margin ")
          .Append(" from rtm_transaction_details T inner join rtm_daily_upload_details D on T.upload_details_id = D.id and D.is_active = 1")
          .Append(" left Join px_code_entity_mapping_sequence U on U.orig_utility_id = D.px_for_id")
            .Append(" left join bid_area c on c.short_name = u.bid_area and c.is_active=1 and c.atc_marg_calc_inc = 1")
          .Append(" where D.type = 3 ")
          .Append(" and D.upload_date = :")
          .Append(UtilConstants.CURTAILMENT_DATE_ID)
          .Append(" and T.TIME_BLOCK >= :")
           .Append(UtilConstants.FIELD_FROM_BLOCK)
           .Append(" and T.TIME_BLOCK <= :")
           .Append(UtilConstants.FIELD_TO_BLOCK)
           .Append(" and D.PX_ID = :")
           .Append(UtilConstants.FIELD_PX_ID)
          .ToString();

        public static string QUERY_GET_PX_Ratio = "select round(provisional_umcv/(select sum(provisional_umcv) as total_umcv from dam_dashboard_px where date_id={0} and process_type={2}),15) as ratio from dam_dashboard_px where date_id={0} and px_id='{1}' and process_type={2}";

        public static string QUERY_GET_ALL_PX_RATIO = "select px_id,round(provisional_umcv/(select sum(provisional_umcv) as total_umcv from dam_dashboard_px where provisional_status = 1 and date_id={0} and process_type={1}),15) as ratio from dam_dashboard_px where provisional_status = 1 and date_id={0} and process_type={1}";

        public static string QUERY_SAVE_ALLOCATED_MARGIN_DATA = new StringBuilder()
            .Append("INSERT INTO PX_ALLOCATED_MARGIN (UPLOAD_DATE,PX_ID,PX_FOR_ID,TIME_BLOCK_ID,TYPE,IMPORT_EXPORT_TYPE,ALLOCATED_MARGIN,PROCESS_TYPE,CREATED_BY,CREATED_ON) VALUES ( :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_FOR_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_TIMEBLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_INJECTEE_DRAWEE_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_ALLOCATED_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_BY)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_ON).Append(")")
            .ToString();

        public static string QUERY_SAVE_RTM_ALLOCATED_MARGIN_DATA = new StringBuilder()
            .Append("INSERT INTO RTM_ALLOCATED_MARGIN (UPLOAD_DATE,PX_ID,PX_FOR_ID,RTM_MASTER_ID,TIME_BLOCK_ID,TYPE,IMPORT_EXPORT_TYPE,ALLOCATED_MARGIN,CREATED_BY,CREATED_ON) VALUES ( :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_PX_FOR_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_RTM_MASTER_ID)
            .Append(", :")
            .Append(UtilConstants.FIELD_TIMEBLOCK)
            .Append(", :")
            .Append(UtilConstants.FIELD_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_INJECTEE_DRAWEE_TYPE)
            .Append(", :")
            .Append(UtilConstants.FIELD_ALLOCATED_MW)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_BY)
            .Append(", :")
            .Append(UtilConstants.FIELD_CREATED_ON).Append(")")
            .ToString();

        public static string ALLOCATION_ON_NOCONGESTION = new StringBuilder()
            .Append("update	px_transaction_details trn set 	trn.allocated_mw = trn.mw, trn.MODIFIED_BY = :")
            .Append(UtilConstants.FIELD_MODIFIED_BY).Append(" , trn.MODIFIED_ON =:").Append(UtilConstants.FIELD_MODIFIED_ON)
            .Append(" where	trn.id	IN	(")
            .Append(" SELECT T.ID FROM px_daily_upload_details D INNER JOIN  px_transaction_details T ON D.ID = T.UPLOAD_DETAILS_ID AND D.upload_date = :")
            .Append(UtilConstants.FIELD_UPLOAD_DATE)
            .Append(" AND D.PROCESS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(" AND D.IS_ACTIVE = 1)").ToString();

        public static string QUERY_FETCH_WBES_STATUS = new StringBuilder()
            .Append("select WBES_STATUS from rtm_dashboard_nldc where date_id = {0} and rtm_master_id = {1}")
            .ToString();
        public static string QUERY_FETCH_ENTITY_WISE_COUNT_BY_PX = new StringBuilder()
            .Append(@"WITH ENTITY_COUNT AS
                    (SELECT A.WBES_PX_CODE AS PX_ID, A.NOAR_APPLICANT_ID AS PX, Count(D.ID) AS CNT FROM CONFIG_VALUES C
                    INNER JOIN APPLICANT_MAPPING A ON A.NOAR_APPLICANT_ID = C.VALUE AND C.KEY like 'COLLECTIVE_TRANSACTION_PX_USER%'
                    LEFT JOIN PX_ENTITY_WISE_DAILY_DATA D ON A.NOAR_APPLICANT_ID = D.PX_ID AND D.IS_ACTIVE = 1 AND D.PROCESS_TYPE = {1} AND D.UPLOAD_DATE = {0}
                    GROUP BY A.WBES_PX_CODE, A.NOAR_APPLICANT_ID),
                    EMAILID AS
                    (select C.VALUE as PX, listagg(DISTINCT U.EMAIL, ',') as EMAILS from USERS U
                    INNER JOIN CONFIG_VALUES C ON U.ENTITY_ID = C.VALUE AND C.KEY like 'COLLECTIVE_TRANSACTION_PX_USER%' AND U.IS_VALID = 1
                    GROUP BY C.VALUE)
                    SELECT C.PX_ID, C.CNT, E.EMAILS FROM ENTITY_COUNT C INNER JOIN EMAILID E ON C.PX = E.PX")
            .ToString();
        public static string QUERY_SAVE_BID_PROCESSING_CLEARANCE_DATA_DAM = new StringBuilder()
            .Append("INSERT INTO TRAS_BID_PROCESSING_CLEARED_DAM (DATE_ID, TIME_BLOCK_ID, TRAS_TYPE, TRAS_PORTFOLIO_ID, NOAR_ID, PX_ID, CLEARED_VOLUME_MW,MCP, MCP_ORIGINAL,TRAS_MASKED_ID) VALUES ( :")
            .Append(FIELD_DATE_ID)
            .Append(", :")
            .Append(FIELD_BLOCK_ID)
            .Append(", :")
            .Append(FIELD_TRAS_TYPE)
            .Append(", :")
            .Append(FIELD_TRAS_PORTFOLIO_ID)
            .Append(", :")
            .Append(FIELD_NOAR_ID)
            .Append(", :")
            .Append(FIELD_PX_ID)
            .Append(", :")
            .Append(FIELD_CLEARED_VOLUME)
            .Append(", :")
            .Append(FIELD_MCP)
            .Append(", :")
            .Append(FIELD_MCP)
            .Append(", :")
            .Append(FIELD_TRAS_PORTFOLIO_MASKED_ID)
            .Append(" )").ToString();
        public static string QUERY_SAVE_BID_PROCESSING_CLEARANCE_DATA_RTM = new StringBuilder()
           .Append("INSERT INTO TRAS_BID_PROCESSING_CLEARED_RTM (DATE_ID, TIME_BLOCK_ID, TRAS_TYPE, TRAS_PORTFOLIO_ID, NOAR_ID, PX_ID, CLEARED_VOLUME_MW,MCP,RTM_MASTER_ID,TRAS_MASKED_ID,MCP_ORIGINAL) VALUES ( :")
           .Append(FIELD_DATE_ID)
           .Append(", :")
           .Append(FIELD_BLOCK_ID)
           .Append(", :")
           .Append(FIELD_TRAS_TYPE)
           .Append(", :")
           .Append(FIELD_TRAS_PORTFOLIO_ID)
           .Append(", :")
           .Append(FIELD_NOAR_ID)
           .Append(", :")
           .Append(FIELD_PX_ID)
           .Append(", :")
           .Append(FIELD_CLEARED_VOLUME)
           .Append(", :")
           .Append(FIELD_MCP)
            .Append(", :")
           .Append(UtilConstants.FIELD_TRAS_RTM_MASTER_ID)
           .Append(", :")
           .Append(FIELD_TRAS_PORTFOLIO_MASKED_ID)
           .Append(", :")
           .Append(FIELD_MCP)
           .Append(" )").ToString();
        public static string QUERY_SAVE_CLEARANCE_STATUS = new StringBuilder()
            .Append("INSERT INTO TRAS_CLEARING_ACTIVITY_STATUS (DATE_ID, TIMEBLOCK, TRAS_TYPE, " +
            "PROCESS_TYPE, TRAS_REQUIREMENT_MW, CLEARED_MW, STATUS,CREATED_BY,IS_ACTIVE, RTM_MASTER_ID, IS_REQUIREMENT_MET) VALUES ( :")
            .Append(FIELD_DATE_ID)
            .Append(", :")
            .Append(FIELD_BLOCK_ID)
            .Append(", :")
            .Append(FIELD_TRAS_TYPE)
            .Append(", :")
            .Append(FIELD_PROCESS_TYPE)
            .Append(", :")
            .Append(FIELD_TRAS_REQ_MW)
            .Append(", :")
            .Append(FIELD_CLEARED_VOLUME)
            .Append(", :")
            .Append(FIELD_TRAS_STATUS)
            .Append(", :")
            .Append(FIELD_CREATED_BY)       
            .Append(" ,1")
            .Append(", :")
            .Append(FIELD_RTM_MASTER_ID)
            .Append(", :")
            .Append(FIELD_TRAS_REQ_MET)
            .Append(" )").ToString();
        public static string QUERY_DELETE_OLD_CLEARANCE_DATA = new StringBuilder()
            .Append("DELETE FROM TRAS_BID_PROCESSING_CLEARED_DAM WHERE DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND TRAS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .ToString();
        public static string QUERY_DELETE_OLD_CLEARANCE_DATA_RTM = new StringBuilder()
            .Append("DELETE FROM TRAS_BID_PROCESSING_CLEARED_RTM WHERE DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND TRAS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)
            .Append(" AND RTM_MASTER_ID = :")
            .Append(UtilConstants.FIELD_TRAS_RTM_MASTER_ID)
            .ToString();
        public static string QUERY_UPDATE_OLD_CLEARANCE_DATA = new StringBuilder()
            .Append("UPDATE TRAS_CLEARING_ACTIVITY_STATUS SET IS_ACTIVE = 0 WHERE DATE_ID = :")
            .Append(UtilConstants.FIELD_DATE_ID)
            .Append(" AND TRAS_TYPE = :")
            .Append(UtilConstants.FIELD_TRAS_TYPE)
            .Append(" AND PROCESS_TYPE = :")
            .Append(UtilConstants.FIELD_PROCESS_TYPE)            
            .ToString();
        public static string QUERY_CLAUSE_CLEARANCE_STATUS_RTM = new StringBuilder()
            .Append(" AND RTM_MASTER_ID = :")
            .Append(UtilConstants.FIELD_TRAS_RTM_MASTER_ID).ToString();
        public static string QUERY_SAVE_ANCILLARY_SHORTFALL_DATA = new StringBuilder()
            .Append("INSERT INTO TRAS_RLDC_GENERATOR_SELLERWISE_DETAIL (TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID, ACRONYM, DEC_DET_COMMENTS, DEC_DET_DC_OFF_BAR, DEC_DET_DC_ONBAR_FOR_SCHD, DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_RAMP_DOWN, DEC_DET_RAMP_UP, DEC_DET_REVISION_NO, DEC_DET_SELLER_DC_TOTAL, DEC_DET_SELLER_ONBAR_INPUT, DEC_DET_TECH_MIN, NET_SCHD_SUMM_AS_EMERGENCY, NET_SCHD_SUMM_AS_SHORTFALL, NET_SCHD_SUMM_MBAS_DAM_HPX, NET_SCHD_SUMM_MBAS_DAM_IEX, NET_SCHD_SUMM_MBAS_DAM_PXI, NET_SCHD_SUMM_MBAS_RTM_HPX, NET_SCHD_SUMM_MBAS_RTM_IEX, NET_SCHD_SUMM_MBAS_RTM_PXI, NET_SCHD_SUMM_NET_TOTAL, NET_SCHD_SUMM_SCED, TIME_BLOCK_ID, DEC_DET_SELLERACR) VALUES ( :")
            .Append(FIELD_TRAS_SHORTFALL_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_ACRONYM)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_COMMENTS)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_DC_OFF_BAR)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_DC_ONBAR_FOR_SCHD)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_REVISION_NO)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_ONBAR_INPUT)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_EMERGENCY)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_SHORTFALL)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_HPX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_IEX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_PXI)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_HPX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_IEX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_PXI)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_SCED)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_ACRONYM)
            .Append(" )").ToString();

        public static string QUERY_SAVE_ANCILLARY_SHORTFALL_MASTER_DATA = new StringBuilder()
            .Append("INSERT INTO TRAS_WBES_SCHEDULE_MASTER (DATES, FULL_SCHD_REVISION_NO, SCHEDULE_REMARKS, API_REMARKS, SCHEDULE_PUBLISHED_TIME, REGION_ID, IS_ACTIVE, DATE_ID ) VALUES ( :")
            .Append(FIELD_TRAS_MASTER_DATES)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_FULL_SCHD_REVISION_NO)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_REMARKS)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_API_REMARKS)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_REGION_ID)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_IS_ACTIVE)
             .Append(", :")
            .Append(FIELD_DATE_ID)
            .Append(" )")
            .Append(" RETURNING TRAS_WSM_ID INTO ")
            .Append(":")
            .Append(UtilConstants.FIELD_ID)
            .ToString();
        public static string QUERY_GET_ANCILLARY_SHORTFALL_ACTIVE_REVISION = new StringBuilder()
            .Append("SELECT MAX(ARCHIVE_REVISION_NO) AS ARCHIVE_REVISION_NO FROM TRAS_RLDC_SHORTFALL_ARCHIVE WHERE IS_ACTIVE = 1 AND DATES = :")
            .Append(FIELD_DATE_ID)
            .ToString();
        public static string QUERY_SAVE_ANCILLARY_SHORTFALL_ARCHIVE_DATA = new StringBuilder()
            .Append("INSERT INTO TRAS_RLDC_SHORTFALL_ARCHIVE (DATES, FULL_SCHD_REVISION_NO, SCHEDULE_REMARKS, API_REMARKS, SCHEDULE_PUBLISHED_TIME, ACRONYM, NET_SCHD_SUMM_AS_SHORTFALL, NET_SCHD_SUMM_AS_EMERGENCY, NET_SCHD_SUMM_SCED, NET_SCHD_SUMM_MBAS_DAM_IEX, NET_SCHD_SUMM_MBAS_DAM_PXI, NET_SCHD_SUMM_MBAS_DAM_HPX, NET_SCHD_SUMM_MBAS_RTM_IEX, NET_SCHD_SUMM_MBAS_RTM_PXI, NET_SCHD_SUMM_MBAS_RTM_HPX, NET_SCHD_SUMM_NET_TOTAL, DEC_DET_SELLERACR, DEC_DET_SELLER_ONBAR_INPUT, DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_DC_ONBAR_FOR_SCHD, DEC_DET_DC_OFF_BAR, DEC_DET_SELLER_DC_TOTAL, DEC_DET_RAMP_UP, DEC_DET_RAMP_DOWN, DEC_DET_TECH_MIN, DEC_DET_COMMENTS, DEC_DET_REVISION_NO, ARCHIVE_REVISION_NO, REGION_ID, IS_ACTIVE) VALUES ( :")
            .Append(FIELD_TRAS_MASTER_DATES)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_FULL_SCHD_REVISION_NO)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_REMARKS)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_API_REMARKS)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_ACRONYM)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_SHORTFALL)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_AS_EMERGENCY)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_SCED)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_IEX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_PXI)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_DAM_HPX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_IEX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_PXI)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_MBAS_RTM_HPX)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_ACRONYM)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_ONBAR_INPUT)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_DC_ONBAR_FOR_SCHD)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_DC_OFF_BAR)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_COMMENTS)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_DEC_DET_REVISION_NO)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_ARCHIVE_ID)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_REGION_ID)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_IS_ACTIVE)
            .Append(" )").ToString();
        public static string QUERY_UPDATE_ANCILLARY_SHORTFALL_ARCHIVE_DATA = new StringBuilder()
            .Append("UPDATE TRAS_RLDC_SHORTFALL_ARCHIVE SET IS_ACTIVE = 0 WHERE REGION_ID = :")
            .Append(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID)
            .Append(" AND DATES =:")
            .Append(FIELD_DATE_ID)
            .ToString();
        public static string QUERY_DELETE_ANCILLARY_SHORTFALL_MASTER_DATA = new StringBuilder()
            .Append("DELETE FROM TRAS_WBES_SCHEDULE_MASTER WHERE DATE_ID = :")
            .Append(FIELD_DATE_ID).Append(" AND REGION_ID = :")
            .Append(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID)
            .ToString();
        public static string QUERY_DELETE_ANCILLARY_SHORTFALL_DATA = new StringBuilder()
            .Append("DELETE FROM TRAS_WBES_SCHEDULE_GENERATOR_DETAILS WHERE TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID IN")
            .Append(" (SELECT TRAS_WSM_ID FROM TRAS_WBES_SCHEDULE_MASTER WHERE DATE_ID = :")
            .Append(FIELD_DATE_ID).Append(" AND REGION_ID = :")
            .Append(Constants.FIELD_TRAS_MASTER_SCHEDULE_REGION_ID).Append(" )")
            .ToString();
        public static string QUERY_GET_ANCILLARY_SHORTFALL_MASTER_ID_FOR_A_REGION = new StringBuilder()
            .Append("SELECT ID FROM TRAS_RLDC_GENERATOR_SHORTFALL_MASTER WHERE REGION_ID = :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_REGION_ID)
            .ToString();

        public static string QUERY_SAVE_GENERATOR_FLAG_PULL_HISTORY_DATA = new StringBuilder()
            .Append("INSERT INTO TRAS_GENERATORS_FLAG_PULL_HISTORY (DATE_ID, TIME_BLOCK_ID, ACRONYM, TECH_MIN_SUPP_REQ, IS_EXCLUDED, IS_ACTIVE, CREATED_BY, IS_OPEN_SUPPORT) VALUES ( :")
            .Append(FIELD_DATE_ID)
            .Append(", :")
            .Append(FIELD_BLOCK_ID)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_ACRONYM)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_TECH_MIN_REQ)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_IS_EXCLUDED)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_IS_ACTIVE)
            .Append(", :")
            .Append(FIELD_CREATED_BY)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_TRAS_GENERATOR_FLAG_IS_OPEN_SUPPORT)
            .Append(" )").ToString();

        

        public static string QUERY_UPDATE_GENERATOR_FLAG_PULL_HISTORY_DATA_IS_ACTIVE = new StringBuilder()
            .Append("UPDATE TRAS_GENERATORS_FLAG_PULL_HISTORY SET IS_ACTIVE = 0 Where ID IN ")
            .ToString();

        //public static string QUERY_UPDATE_GENERATOR_FLAG_PULL_HISTORY_DATA_IS_ACTIVE = new StringBuilder()
        //    .Append("UPDATE TRAS_GENERATORS_FLAG_PULL_HISTORY SET IS_ACTIVE = 0 Where DATE_ID =:")
        //    .Append(FIELD_DATE_ID)
        //    .Append(" AND TIME_BLOCK_ID =:")
        //    .Append(FIELD_BLOCK_ID)
        //    .Append(" AND ID IN (:")
        //    .Append(FIELD_ID)
        //    .Append(" )")
        //    .ToString();
        public static string QUERY_UPDATE_GENERATOR_CONFIG_FROM_FLAG_PULL_HISTORY_DATA= new StringBuilder()
            .Append(" MERGE INTO TRAS_GENERATOR_DESP_CONFIG TGDC USING(")
            .Append(" SELECT M.DATE_ID , M.TIME_BLOCK_ID, M.ACRONYM, M.TECH_MIN_SUPP_REQ, M.IS_EXCLUDED, M.IS_ACTIVE, M.IS_OPEN_SUPPORT")
            .Append(" FROM TRAS_GENERATORS_FLAG_PULL_HISTORY M")
            .Append(" WHERE M.IS_ACTIVE = 1")
            .Append(" AND M.DATE_ID = :")
            .Append(FIELD_DATE_ID)
            .Append(" AND M.TIME_BLOCK_ID BETWEEN :")
            .Append(FIELD_FROM_BLOCK_ID)
            .Append(" AND :")
            .Append(FIELD_TO_BLOCK_ID)
            .Append(" ) SOURCE_DATA ON(")
            .Append(" TGDC.DATE_ID = SOURCE_DATA.DATE_ID")
            .Append(" AND TGDC.TIME_BLOCK_ID = SOURCE_DATA.TIME_BLOCK_ID")
            .Append(" AND TGDC.ACRONYM = SOURCE_DATA.ACRONYM)")
            .Append(" WHEN MATCHED THEN UPDATE SET TGDC.TECH_MIN_SUPP_REQ = SOURCE_DATA.TECH_MIN_SUPP_REQ,")
            .Append(" TGDC.IS_EXCLUDED = SOURCE_DATA.IS_EXCLUDED, TGDC.IS_OPEN_SUPPORT = SOURCE_DATA.IS_OPEN_SUPPORT")
            .ToString();

        public static string QUERY_SAVE_ANCILLARY_EMERGENCY_DATA = new StringBuilder()
           .Append("INSERT INTO TRAS_WBES_SCHEDULE_GENERATOR_DETAILS (TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID, ACRONYM, DEC_DET_RAMP_DOWN, DEC_DET_RAMP_UP, DEC_DET_SELLER_DC_TOTAL, DEC_DET_TECH_MIN, NET_SCHD_SUMM_NET_TOTAL, TIME_BLOCK_ID, NET_SCHD_SUMM_SCED, DEC_DET_DC_OFF_BAR, DEC_DET_NORMATIVE_DC_ONBAR, IS_INTRA_STATE, TECH_MIN_PERCENT, DC_OFFBAR, DC_ONBAR_OC, DC_ONBAR_CC ) VALUES ( :")
           .Append(FIELD_TRAS_SHORTFALL_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_ACRONYM)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_DOWN)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_DEC_DET_RAMP_UP)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_DEC_DET_SELLER_DC_TOTAL)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_DEC_DET_TECH_MIN)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_NET_SCHD_SUMM_NET_TOTAL)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_SCED_ONBAR_CC_AMOUNT)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_SCED_ONBAR_OC_AMOUNT)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_DEC_DET_NORMATIVE_DC_ONBAR)
           .Append(", :")
           .Append(FIELD_TRAS_SHORTFALL_IS_INTRA_STATE)
           .Append(", :")
           .Append(FIELD_TECH_MIN_PERCENT)
            .Append(", :")
           .Append(FIELD_DC_OFFBAR)
            .Append(", :")
           .Append(FIELD_DC_ONBAR_OC)
            .Append(", :")
           .Append(FIELD_DC_ONBAR_CC)
           .Append(" )").ToString();

        #endregion

        public static string QUERY_DELETE_TRAS_INTRA_STATE_DATA = new StringBuilder()
            .Append("DELETE FROM TRAS_INTRASTATE_GENERATOR_SCHEDULE_DETAIL WHERE INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID IN")
            .Append(" (SELECT INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID FROM TRAS_INTRASTATE_GENERATOR_SCHEDULE_MASTER WHERE DATE_ID = :")
            .Append(FIELD_DATE_ID).Append(" )")
            .ToString();

        public static string QUERY_DELETE_TRAS_INTRA_STATE_MASTER_DATA = new StringBuilder()
            .Append("DELETE FROM TRAS_INTRASTATE_GENERATOR_SCHEDULE_MASTER WHERE DATE_ID = :")
            .Append(FIELD_DATE_ID)
            .ToString();

        public static string QUERY_SAVE_INTRA_STATE_MASTER_DATA = new StringBuilder()
            .Append("INSERT INTO TRAS_INTRASTATE_GENERATOR_SCHEDULE_MASTER (DATE_ID, SCHEDULE_PUBLISHED_TIME, REVISION_NO, CREATED_ON ) VALUES ( :")
            .Append(FIELD_DATE_ID)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_SCHEDULE_PUBLISHED_TIME)
            .Append(", :")
            .Append(FIELD_TRAS_MASTER_REVISION_NO)
            .Append(", :")
            .Append(FIELD_CREATED_ON)
            .Append(" )")
            .Append(" RETURNING INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID INTO ")
            .Append(":")
            .Append(UtilConstants.FIELD_ID)
            .ToString();
        public static string QUERY_SAVE_INTRA_STATE_DETAIL_DATA = new StringBuilder()
            .Append("INSERT INTO TRAS_INTRASTATE_GENERATOR_SCHEDULE_DETAIL (INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID, ACRONYM, NET, DC, SCED_ONBAR_OC, SCED_ONBAR_CC, RAMP_UP, RAMP_DOWN, TECH_MIN, TIME_BLOCK_ID, TECH_MIN_PERCENT  ) VALUES ( :")
            .Append(FIELD_INTRASTATE_GENERATOR_SCHEDULE_MASTER_ID)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_ACRONYM)
            .Append(", :")
            .Append(FIELD_NET)
            .Append(", :")
            .Append(FIELD_DC)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_SCED_ONBAR_OC_AMOUNT)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_SCED_ONBAR_CC_AMOUNT)
            .Append(", :")
            .Append(FIELD_RAMP_UP)
            .Append(", :")
            .Append(FIELD_RAMP_DOWN)
            .Append(", :")
            .Append(FIELD_TECH_MIN)
            .Append(", :")
            .Append(FIELD_TRAS_SHORTFALL_TIME_BLOCK_ID)
            .Append(", :")
            .Append(FIELD_TECH_MIN_PERCENT)
            .Append(" )").ToString();

        public static string QUERY_DELETE_SPINNING_RESERVE_SCHEDULE_DATA = new StringBuilder()
            .Append("DELETE FROM TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE")
            .Append(" WHERE DATE_ID = :")
            .Append(FIELD_DATE_ID)
            .Append(" AND TIME_BLOCK_ID BETWEEN :")
            .Append(FIELD_FROM_BLOCK_ID)
            .Append(" AND 96")
            .ToString();

        public static string QUERY_INSERT_SPINNING_RESERVE_SCHEDULE_DATA = @"INSERT INTO TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE 
            (ACRONYM, FUEL_TYPE_NAME, NET_SCHD_SUMM_NET_TOTAL, DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_SELLER_DC_TOTAL, 
            DEC_DET_RAMP_UP, DEC_DET_RAMP_DOWN, TECH_MIN_MW, DATE_ID, TIME_BLOCK_ID, TECH_MIN_PERCENT, DC_OFFBAR, DC_ONBAR_OC, DC_ONBAR_CC) SELECT ACRONYM, 
            '' AS FUEL_TYPE_NAME, NET_SCHD_SUMM_NET_TOTAL, DEC_DET_NORMATIVE_DC_ONBAR, DEC_DET_SELLER_DC_TOTAL, DEC_DET_RAMP_UP, 
            DEC_DET_RAMP_DOWN, GREATEST(D.DEC_DET_TECH_MIN, (D.DEC_DET_NORMATIVE_DC_ONBAR*(CASE WHEN D.TECH_MIN_PERCENT = 0 THEN 55 
            ELSE d.TECH_MIN_PERCENT END))/100) AS TECH_MIN_MW, M.DATE_ID AS DATE_ID, TIME_BLOCK_ID, TECH_MIN_PERCENT, DC_OFFBAR, DC_ONBAR_OC, DC_ONBAR_CC FROM TRAS_WBES_SCHEDULE_MASTER M 
            JOIN TRAS_WBES_SCHEDULE_GENERATOR_DETAILS D ON M.TRAS_WSM_ID = D.TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID
            JOIN (SELECT DISTINCT NOAR_UTILITY_ID, WBES_ACRONYM FROM UTILITY_WBES_NOAR_MAPPING) UM ON UM.WBES_ACRONYM = D.ACRONYM
            JOIN UTILITIES U ON U.ORIG_UTILITY_ID = UM.NOAR_UTILITY_ID AND U.IS_ACTIVE = 1 AND U.REJECTED = 0
            JOIN TRAS_GENERATOR_MAPPING GM ON U.NEW_PX_CODE = GM.NOAR_ID AND GM.IS_ACTIVE = 1 AND GM.GENERATOR_TYPE IN(1,3)
            LEFT JOIN TRAS_EXCLUDED_GENERATORS EG ON U.NEW_PX_CODE = EG.NOAR_ID AND EG.IS_ACTIVE = 1
            WHERE M.IS_ACTIVE = 1 AND M.DATE_ID = :DATE_ID AND D.TIME_BLOCK_ID BETWEEN :FROM_BLOCK_ID AND 96 AND NVL(EG.EXCLUDED,0) = 0";

        public static string QUERY_UPDATE_SPINNING_RESERVE_SCHEDULE_DATA = @"MERGE INTO TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE SR
            USING (
                SELECT
                    D.ACRONYM,
                    D.NET_SCHD_SUMM_NET_TOTAL
                FROM TRAS_WBES_SCHEDULE_MASTER M
                JOIN TRAS_WBES_SCHEDULE_GENERATOR_DETAILS D
                  ON M.TRAS_WSM_ID = D.TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID
                WHERE M.IS_ACTIVE = 1
                  AND M.DATE_ID = :DATE_ID
                  AND D.TIME_BLOCK_ID = :TIME_BLOCK_ID
            ) src
            ON (
                SR.ACRONYM = src.ACRONYM
                AND SR.DATE_ID = :DATE_ID
                AND SR.TIME_BLOCK_ID = :TIME_BLOCK_ID
            )
            WHEN MATCHED THEN
              UPDATE SET SR.AFTER_CALC_NET_SCHD = src.NET_SCHD_SUMM_NET_TOTAL";

    }
}
