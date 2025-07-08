namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class TallChecklistDa
    {
        private static string _cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private TallChecklist _entCheck;

        public TallChecklist BuscarbyId(int id, int idbodega)
        {
            TallChecklist entCheck;
            this._entCheck = new TallChecklist();
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_BuscarCkeckbyId", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command1.Parameters[0].Value = id;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[1].Value = idbodega;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entCheck = this._entCheck;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this._entCheck = this.ReadEntityCheck(values);
                }
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return entCheck;
        }
        public int InsUpCheckConductor(TallChecklist entCheck)
        {
            int num;
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsUpCheckConductor", connection);
                command1.CommandType = CommandType.StoredProcedure;

                SqlParameter parameter = new SqlParameter("@IdCamion", SqlDbType.Int)
                {
                    SourceColumn = "IdCamion"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdCamion"].Value = entCheck.IdCamion;

                parameter = new SqlParameter("@FechaIngreso", SqlDbType.DateTime)
                {
                    SourceColumn = "FechaIngreso"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FechaIngreso"].Value = entCheck.FechaIngreso;

                parameter = new SqlParameter("@IdConductor", SqlDbType.Int)
                {
                    SourceColumn = "IdConductor"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdConductor"].Value = entCheck.IdConductor;

                parameter = new SqlParameter("@IdRampla", SqlDbType.Int)
                {
                    SourceColumn = "IdRampla"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdRampla"].Value = entCheck.IdRampla;

                parameter = new SqlParameter("@IdUsuarioCreador", SqlDbType.Int)
                {
                    SourceColumn = "IdUsuarioCreador"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdUsuarioCreador"].Value = entCheck.IdUsuarioCreador;

                parameter = new SqlParameter("@IdBodega", SqlDbType.Int)
                {
                    SourceColumn = "IdBodega"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdBodega"].Value = entCheck.IdBodega;

                parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Id"].Direction = ParameterDirection.Output;
                command1.Parameters["@Id"].Value = 0;

                parameter = new SqlParameter("@IdEstado", SqlDbType.Int)
                {
                    SourceColumn = "IdEstado"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdEstado"].Value = entCheck.IdEstado;

                parameter = new SqlParameter("@FechaEntrega", SqlDbType.DateTime)
                {
                    SourceColumn = "FechaEntrega"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FechaEntrega"].Value = entCheck.FechaEntrega;

                parameter = new SqlParameter("@HORA_ENTREGA", SqlDbType.VarChar)
                {
                    SourceColumn = "@HORA_ENTREGA"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@HORA_ENTREGA"].Value = entCheck.HoraLlegada;

                command1.ExecuteNonQuery();
                num = Convert.ToInt32(command1.Parameters["@Id"].Value);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        public void EliminarObsConductor(int id)
        {
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_DelObservConductor", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = id;
                command1.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
            }
        }

        public int ExisteCheckOt(int numCheck)
        {
            int num;
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_ExisteCheckOT", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idCheck", SqlDbType.Int)
                {
                    SourceColumn = "idCheck"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = numCheck;
                num = Convert.ToInt32(command1.ExecuteScalar());
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        public IList<TallChecklist> GetListadoCheckList(string desde, string hasta, string numCheck, string conductor, string camion, string rampla, string estado, int idbodega)
        {
            IList<TallChecklist> list2;
            List<TallChecklist> list = new List<TallChecklist>();
            TallChecklist item = new TallChecklist();
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_ListadoCheckList", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@desde", SqlDbType.DateTime, 50, "desde"));
            command1.Parameters[0].Value = desde;
            command1.Parameters.Add(new SqlParameter("@hasta", SqlDbType.DateTime, 50, "hasta"));
            command1.Parameters[1].Value = hasta;
            command1.Parameters.Add(new SqlParameter("@idCheck", SqlDbType.VarChar, 50, "idCheck"));
            command1.Parameters[2].Value = numCheck;
            command1.Parameters.Add(new SqlParameter("@estado", SqlDbType.Int, 50, "estado"));
            command1.Parameters[3].Value = estado;
            command1.Parameters.Add(new SqlParameter("@idcamion", SqlDbType.VarChar, 50, "idcamion"));
            command1.Parameters[4].Value = camion;
            command1.Parameters.Add(new SqlParameter("@idrampla", SqlDbType.VarChar, 50, "idrampla"));
            command1.Parameters[5].Value = rampla;
            command1.Parameters.Add(new SqlParameter("@idconductor", SqlDbType.VarChar, 250, "idconductor"));
            command1.Parameters[6].Value = conductor;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 250, "idbodega"));
            command1.Parameters[7].Value = idbodega;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        list2 = list;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    item = ReadEntityCheckParte(values);
                    list.Add(item);
                }
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return list2;
        }

        public void InsUpCheck(TallChecklist entCheck)
        {
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsUpCheck", connection);
                command1.CommandType = CommandType.StoredProcedure;

                SqlParameter parameter = new SqlParameter("@ID", SqlDbType.Int)
                {
                    SourceColumn = "ID"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@ID"].Value = entCheck.Id;

                // Agregar parámetros para cada campo, usando los nombres descriptivos

                parameter = new SqlParameter("@OpticosMayores", SqlDbType.Bit)
                {
                    SourceColumn = "OpticosMayores"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@OpticosMayores"].Value = entCheck.OpticosMayores;

                parameter = new SqlParameter("@Neblineros", SqlDbType.Bit)
                {
                    SourceColumn = "Neblineros"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Neblineros"].Value = entCheck.Neblineros;

                parameter = new SqlParameter("@AlarmaRetroceso", SqlDbType.Bit)
                {
                    SourceColumn = "AlarmaRetroceso"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@AlarmaRetroceso"].Value = entCheck.AlarmaRetroceso;

                parameter = new SqlParameter("@Viraje", SqlDbType.Bit)
                {
                    SourceColumn = "Viraje"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Viraje"].Value = entCheck.Viraje;

                parameter = new SqlParameter("@Estacionamiento", SqlDbType.Bit)
                {
                    SourceColumn = "Estacionamiento"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Estacionamiento"].Value = entCheck.Estacionamiento;

                parameter = new SqlParameter("@LuzPatente", SqlDbType.Bit)
                {
                    SourceColumn = "LuzPatente"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@LuzPatente"].Value = entCheck.LuzPatente;

                parameter = new SqlParameter("@LucesFreno", SqlDbType.Bit)
                {
                    SourceColumn = "LucesFreno"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@LucesFreno"].Value = entCheck.LucesFreno;

                parameter = new SqlParameter("@Direccion", SqlDbType.Bit)
                {
                    SourceColumn = "Direccion"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Direccion"].Value = entCheck.Direccion;

                parameter = new SqlParameter("@Traccion", SqlDbType.Bit)
                {
                    SourceColumn = "Traccion"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Traccion"].Value = entCheck.Traccion;

                parameter = new SqlParameter("@CodigosFalla", SqlDbType.Bit)
                {
                    SourceColumn = "CodigosFalla"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@CodigosFalla"].Value = entCheck.CodigosFalla;

                parameter = new SqlParameter("@PisoRamplaRemolque", SqlDbType.Bit)
                {
                    SourceColumn = "PisoRamplaRemolque"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@PisoRamplaRemolque"].Value = entCheck.PisoRamplaRemolque;

                parameter = new SqlParameter("@Agua", SqlDbType.Bit)
                {
                    SourceColumn = "Agua"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Agua"].Value = entCheck.Agua;

                parameter = new SqlParameter("@AceiteMotor", SqlDbType.Bit)
                {
                    SourceColumn = "AceiteMotor"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@AceiteMotor"].Value = entCheck.AceiteMotor;

                parameter = new SqlParameter("@AceiteCaja", SqlDbType.Bit)
                {
                    SourceColumn = "AceiteCaja"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@AceiteCaja"].Value = entCheck.AceiteCaja;

                parameter = new SqlParameter("@NeumaticoRepuesto", SqlDbType.Bit)
                {
                    SourceColumn = "NeumaticoRepuesto"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@NeumaticoRepuesto"].Value = entCheck.NeumaticoRepuesto;

                parameter = new SqlParameter("@Balatas", SqlDbType.Bit)
                {
                    SourceColumn = "Balatas"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Balatas"].Value = entCheck.Balatas;

                parameter = new SqlParameter("@Flexibles", SqlDbType.Bit)
                {
                    SourceColumn = "Flexibles"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Flexibles"].Value = entCheck.Flexibles;

                parameter = new SqlParameter("@RegulacionFrenos", SqlDbType.Bit)
                {
                    SourceColumn = "RegulacionFrenos"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@RegulacionFrenos"].Value = entCheck.RegulacionFrenos;

                parameter = new SqlParameter("@FrenoAuxiliar", SqlDbType.Bit)
                {
                    SourceColumn = "FrenoAuxiliar"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FrenoAuxiliar"].Value = entCheck.FrenoAuxiliar;

                parameter = new SqlParameter("@EstadoCajaCambio", SqlDbType.Bit)
                {
                    SourceColumn = "EstadoCajaCambio"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@EstadoCajaCambio"].Value = entCheck.EstadoCajaCambio;

                parameter = new SqlParameter("@SistemaNeumatico", SqlDbType.Bit)
                {
                    SourceColumn = "SistemaNeumatico"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@SistemaNeumatico"].Value = entCheck.SistemaNeumatico;

                parameter = new SqlParameter("@EstadoCarroseria", SqlDbType.Bit)
                {
                    SourceColumn = "EstadoCarroseria"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@EstadoCarroseria"].Value = entCheck.EstadoCarroseria;

                parameter = new SqlParameter("@SistemaDireccion", SqlDbType.Bit)
                {
                    SourceColumn = "SistemaDireccion"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@SistemaDireccion"].Value = entCheck.SistemaDireccion;

                parameter = new SqlParameter("@Tacografo", SqlDbType.Bit)
                {
                    SourceColumn = "Tacografo"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Tacografo"].Value = entCheck.Tacografo;

                parameter = new SqlParameter("@TapasCombustibles", SqlDbType.Bit)
                {
                    SourceColumn = "TapasCombustibles"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@TapasCombustibles"].Value = entCheck.TapasCombustibles;

                parameter = new SqlParameter("@PotenciaMotor", SqlDbType.Bit)
                {
                    SourceColumn = "PotenciaMotor"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@PotenciaMotor"].Value = entCheck.PotenciaMotor;

                parameter = new SqlParameter("@CamParachoque", SqlDbType.Bit)
                {
                    SourceColumn = "CamParachoque"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@CamParachoque"].Value = entCheck.CamParachoque;

                parameter = new SqlParameter("@CadenaAmarre", SqlDbType.Bit)
                {
                    SourceColumn = "CadenaAmarre"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@CadenaAmarre"].Value = entCheck.CadenaAmarre;

                parameter = new SqlParameter("@FugaAire", SqlDbType.Bit)
                {
                    SourceColumn = "FugaAire"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FugaAire"].Value = entCheck.FugasAire;

                parameter = new SqlParameter("@Parabrisa", SqlDbType.Bit)
                {
                    SourceColumn = "Parabrisa"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Parabrisa"].Value = entCheck.Parabrisa;

                parameter = new SqlParameter("@FocosLucesViraje", SqlDbType.Bit)
                {
                    SourceColumn = "FocosLucesViraje"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FocosLucesViraje"].Value = entCheck.FocosLucesViraje;

                parameter = new SqlParameter("@FocosLucesLaterales", SqlDbType.Bit)
                {
                    SourceColumn = "FocosLucesLaterales"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FocosLucesLaterales"].Value = entCheck.FocosLucesLaterales;

                parameter = new SqlParameter("@FocosLucesTraseras", SqlDbType.Bit)
                {
                    SourceColumn = "FocosLucesTraseras"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FocosLucesTraseras"].Value = entCheck.FocosLucesTraseras;

                parameter = new SqlParameter("@FocosLucesFreno", SqlDbType.Bit)
                {
                    SourceColumn = "FocosLucesFreno"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FocosLucesFreno"].Value = entCheck.FocosLucesFreno;

                parameter = new SqlParameter("@FocosLucesPatente", SqlDbType.Bit)
                {
                    SourceColumn = "FocosLucesPatente"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FocosLucesPatente"].Value = entCheck.FocosLucesPatente;

                parameter = new SqlParameter("@FocosLucesRetroceso", SqlDbType.Bit)
                {
                    SourceColumn = "FocosLucesRetroceso"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FocosLucesRetroceso"].Value = entCheck.FocosLucesRetroceso;

                parameter = new SqlParameter("@Chicharras", SqlDbType.Bit)
                {
                    SourceColumn = "Chicharras"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Chicharras"].Value = entCheck.Chicharras;

                parameter = new SqlParameter("@RampBalatas", SqlDbType.Bit)
                {
                    SourceColumn = "RampBalatas"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@RampBalatas"].Value = entCheck.RampBalatas;

                parameter = new SqlParameter("@RampFlexibles", SqlDbType.Bit)
                {
                    SourceColumn = "RampFlexibles"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@RampFlexibles"].Value = entCheck.RampFlexibles;

                parameter = new SqlParameter("@RampRegulacionFrenos", SqlDbType.Bit)
                {
                    SourceColumn = "RampRegulacionFrenos"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@RampRegulacionFrenos"].Value = entCheck.RampRegulacionFrenos;

                parameter = new SqlParameter("@EjeFlotante", SqlDbType.Bit)
                {
                    SourceColumn = "EjeFlotante"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@EjeFlotante"].Value = entCheck.EjeFlotante;

                parameter = new SqlParameter("@MedioEje", SqlDbType.Bit)
                {
                    SourceColumn = "MedioEje"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@MedioEje"].Value = entCheck.EjeMedio;

                parameter = new SqlParameter("@UltimoEje", SqlDbType.Bit)
                {
                    SourceColumn = "UltimoEje"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@UltimoEje"].Value = entCheck.EjeUltimo;

                parameter = new SqlParameter("@EstadoBarandas", SqlDbType.Bit)
                {
                    SourceColumn = "EstadoBarandas"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@EstadoBarandas"].Value = entCheck.EstadoBarandas;

                parameter = new SqlParameter("@RampParachoque", SqlDbType.Bit)
                {
                    SourceColumn = "RampParachoque"
                };
                command1.Parameters.Add(parameter);

                command1.Parameters["@RampParachoque"].Value = entCheck.RampParachoque;

                parameter = new SqlParameter("@PatasApoyo", SqlDbType.Bit)
                {
                    SourceColumn = "PatasApoyo"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@PatasApoyo"].Value = entCheck.PatasApoyo;

                parameter = new SqlParameter("@Mangueras", SqlDbType.Bit)
                {
                    SourceColumn = "Mangueras"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Mangueras"].Value = entCheck.Mangueras;

                parameter = new SqlParameter("@Guardafangos", SqlDbType.Bit)
                {
                    SourceColumn = "Guardafangos"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Guardafangos"].Value = entCheck.Guardafangos;

                parameter = new SqlParameter("@PlacaPatente", SqlDbType.Bit)
                {
                    SourceColumn = "PlacaPatente"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@PlacaPatente"].Value = entCheck.PlacaPatente;

                parameter = new SqlParameter("@EstadoPilares", SqlDbType.Bit)
                {
                    SourceColumn = "EstadoPilares"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@EstadoPilares"].Value = entCheck.EstadoPilares;

                parameter = new SqlParameter("@CuerdaVida", SqlDbType.Bit)
                {
                    SourceColumn = "CuerdaVida"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@CuerdaVida"].Value = entCheck.CuerdaVida;

                parameter = new SqlParameter("@Carpas", SqlDbType.Bit)
                {
                    SourceColumn = "Carpas"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Carpas"].Value = entCheck.Carpas;

                parameter = new SqlParameter("@Cordeles", SqlDbType.Bit)
                {
                    SourceColumn = "Cordeles"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Cordeles"].Value = entCheck.Cordeles;

                parameter = new SqlParameter("@Eslingas", SqlDbType.Bit)
                {
                    SourceColumn = "Eslingas"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Eslingas"].Value = entCheck.Eslingas;

                parameter = new SqlParameter("@Cuartones", SqlDbType.Bit)
                {
                    SourceColumn = "Cuartones"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Cuartones"].Value = entCheck.Cuartones;

                parameter = new SqlParameter("@FuncionamientoEjeFlotante", SqlDbType.Bit)
                {
                    SourceColumn = "FuncionamientoEjeFlotante"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FuncionamientoEjeFlotante"].Value = entCheck.FuncionamientoEjeFlotante;

                parameter = new SqlParameter("@Poncho", SqlDbType.Bit)
                {
                    SourceColumn = "Poncho"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Poncho"].Value = entCheck.Poncho;

                parameter = new SqlParameter("@AlineacionEjes", SqlDbType.Bit)
                {
                    SourceColumn = "AlineacionEjes"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@AlineacionEjes"].Value = entCheck.AlineacionEjes;

                parameter = new SqlParameter("@FugasdeAire", SqlDbType.Bit)
                {
                    SourceColumn = "FugasdeAire"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FugasdeAire"].Value = entCheck.RampFugasAire;

                parameter = new SqlParameter("@CinturonSeguridad", SqlDbType.Bit)
                {
                    SourceColumn = "CinturonSeguridad"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@CinturonSeguridad"].Value = entCheck.CinturonSeguridad;

                parameter = new SqlParameter("@Botiquin", SqlDbType.Bit)
                {
                    SourceColumn = "Botiquin"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Botiquin"].Value = entCheck.Botiquin;

                parameter = new SqlParameter("@TriangulosReflectantes", SqlDbType.Bit)
                {
                    SourceColumn = "TriangulosReflectantes"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@TriangulosReflectantes"].Value = entCheck.TriangulosReflectantes;

                parameter = new SqlParameter("@LlaveRuedas32_33mm", SqlDbType.Bit)
                {
                    SourceColumn = "LlaveRuedas32_33mm"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@LlaveRuedas32_33mm"].Value = entCheck.LlaveRuedas3233Mm;

                parameter = new SqlParameter("@ExtintorChico", SqlDbType.Bit)
                {
                    SourceColumn = "ExtintorChico"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@ExtintorChico"].Value = entCheck.ExtintorChico;

                parameter = new SqlParameter("@ExtintorGrande", SqlDbType.Bit)
                {
                    SourceColumn = "ExtintorGrande"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@ExtintorGrande"].Value = entCheck.ExtintorGrande;

                parameter = new SqlParameter("@GataHidraulica", SqlDbType.Bit)
                {
                    SourceColumn = "GataHidraulica"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@GataHidraulica"].Value = entCheck.GataHidraulica;

                parameter = new SqlParameter("@CunaSeguridad", SqlDbType.Bit)
                {
                    SourceColumn = "CunaSeguridad"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@CunaSeguridad"].Value = entCheck.CunaSeguridad;

                parameter = new SqlParameter("@Documentacion", SqlDbType.Bit)
                {
                    SourceColumn = "Documentacion"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Documentacion"].Value = entCheck.Documentacion;

                parameter = new SqlParameter("@OtroPlacapantente", SqlDbType.Bit)
                {
                    SourceColumn = "OtroPlacapantente"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@OtroPlacapantente"].Value = entCheck.OtroPlacapantente;

                parameter = new SqlParameter("@Fecha_Taller", SqlDbType.DateTime)
                {
                    SourceColumn = "Fecha_Taller"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Fecha_Taller"].Value = entCheck.FechaTaller;

                parameter = new SqlParameter("@FechaEntrega", SqlDbType.DateTime)
                {
                    SourceColumn = "FechaEntrega"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@FechaEntrega"].Value = entCheck.FechaIngresoCheck;

                parameter = new SqlParameter("@Kilometraje", SqlDbType.Decimal)
                {
                    SourceColumn = "Kilometraje"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Kilometraje"].Value = entCheck.EntCamion.kilometraje;

                parameter = new SqlParameter("@IdCamion", SqlDbType.Int)
                {
                    SourceColumn = "IdCamion"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdCamion"].Value = entCheck.EntCamion.idCentroCosto;

                parameter = new SqlParameter("@IdEstado", SqlDbType.Int)
                {
                    SourceColumn = "IdEstado"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdEstado"].Value = entCheck.IdEstado;

                parameter = new SqlParameter("@NumFolio", SqlDbType.VarChar)
                {
                    SourceColumn = "NumFolio"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@NumFolio"].Value = entCheck.Folio;

                parameter = new SqlParameter("@Kilometraje0", SqlDbType.Decimal)
                {
                    SourceColumn = "Kilometraje0"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Kilometraje0"].Value = entCheck.EntRampla.kilometraje;

                parameter = new SqlParameter("@IdRampla", SqlDbType.Int)
                {
                    SourceColumn = "IdRampla"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@IdRampla"].Value = entCheck.EntRampla.idCentroCosto;

                parameter = new SqlParameter("@Hora_Entrega", SqlDbType.VarChar)
                {
                    SourceColumn = "Hora_Entrega"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters["@Hora_Entrega"].Value = entCheck.HoraLlegada;

                command1.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

         

        public void InsUpObservConductor(string comentario, int numCheck, int tipo)
        {
            SqlConnection connection = new SqlConnection(_cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsUpObservConductor", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_check", SqlDbType.Int)
                {
                    SourceColumn = "id_check"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = numCheck;
                parameter = new SqlParameter("@obsConductor", SqlDbType.VarChar, 300)
                {
                    SourceColumn = "obsConductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = comentario;
                parameter = new SqlParameter("@tipo", SqlDbType.Int)
                {
                    SourceColumn = "tipo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = tipo;
                command2.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
            }
        }

        private TallChecklist ReadEntityCheck(object[] obj)
        {
            this._entCheck = new TallChecklist();
            this._entCheck.EntCamion = new mant_prod_centroCosto();
            this._entCheck.EntRampla = new mant_prod_centroCosto();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this._entCheck.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this._entCheck.IdBodega = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                this._entCheck.IdCamion = Convert.ToInt32(obj[2].ToString());
                this._entCheck.EntCamion.idCentroCosto = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                this._entCheck.NombreConductor = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.idCentroCosto = Convert.ToInt32(obj[4].ToString());
                this._entCheck.IdRampla = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                this._entCheck.IdUsuarioCreador = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                this._entCheck.FechaIngreso = Convert.ToDateTime(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.modelo = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.marca = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.ano = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.numinterno = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.patente = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.kilometraje = Convert.ToInt32(Convert.ToDouble(obj[12].ToString()));
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.modelo = obj[13].ToString();
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.marca = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.ano = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.numinterno = obj[0x10].ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.patente = obj[0x11].ToString();
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                this._entCheck.IdConductor = Convert.ToInt32(obj[0x12].ToString());
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                this._entCheck.RutConductor = obj[0x13].ToString();
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.ultimokilometraje = Convert.ToInt32(Convert.ToDouble(obj[20].ToString()));
            }
            if (obj[0x15].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.ultimokilometraje = Convert.ToInt32(Convert.ToDouble(obj[0x15].ToString()));
            }
            if (obj[0x16].GetType() != typeof(DBNull))
            {
                this._entCheck.FechaEntrega = Convert.ToDateTime(obj[0x16].ToString());
            }
            if (obj[0x17].GetType() != typeof(DBNull))
            {
                this._entCheck.IdEstado = Convert.ToInt32(obj[0x17].ToString());
            }
            if (obj[0x18].GetType() != typeof(DBNull)) // this.entCheck.Check_1
            {
                this._entCheck.OpticosMayores = Convert.ToBoolean(obj[0x18].ToString());
            }
            if (obj[0x19].GetType() != typeof(DBNull)) // this.entCheck.Check_2
            {
                this._entCheck.Neblineros = Convert.ToBoolean(obj[0x19].ToString());
            }
            if (obj[0x1a].GetType() != typeof(DBNull)) // this.entCheck.Check_3
            {
                this._entCheck.AlarmaRetroceso = Convert.ToBoolean(obj[0x1a].ToString());
            }
            if (obj[0x1b].GetType() != typeof(DBNull)) // this.entCheck.Check_4
            {
                this._entCheck.Viraje = Convert.ToBoolean(obj[0x1b].ToString());
            }
            if (obj[0x1c].GetType() != typeof(DBNull)) // this.entCheck.Check_5
            {
                this._entCheck.Estacionamiento = Convert.ToBoolean(obj[0x1c].ToString());
            }
            if (obj[0x1d].GetType() != typeof(DBNull)) // this.entCheck.Check_6
            {
                this._entCheck.LuzPatente = Convert.ToBoolean(obj[0x1d].ToString());
            }
            if (obj[30].GetType() != typeof(DBNull)) // this.entCheck.Check_7
            {
                this._entCheck.LucesFreno = Convert.ToBoolean(obj[30].ToString());
            }
            if (obj[0x1f].GetType() != typeof(DBNull)) // this.entCheck.Check_8
            {
                this._entCheck.Direccion = Convert.ToBoolean(obj[0x1f].ToString());
            }
            if (obj[0x20].GetType() != typeof(DBNull)) // this.entCheck.Check_9
            {
                this._entCheck.Traccion = Convert.ToBoolean(obj[0x20].ToString());
            }
            if (obj[0x21].GetType() != typeof(DBNull)) // this.entCheck.Check_10
            {
                this._entCheck.CodigosFalla = Convert.ToBoolean(obj[0x21].ToString());
            }
            if (obj[0x22].GetType() != typeof(DBNull)) // this.entCheck.Check_11
            {
                this._entCheck.PisoRamplaRemolque = Convert.ToBoolean(obj[0x22].ToString());
            }
            if (obj[0x23].GetType() != typeof(DBNull)) // this.entCheck.Check_12
            {
                this._entCheck.Agua = Convert.ToBoolean(obj[0x23].ToString());
            }
            if (obj[0x24].GetType() != typeof(DBNull)) // this.entCheck.Check_13
            {
                this._entCheck.AceiteMotor = Convert.ToBoolean(obj[0x24].ToString());
            }
            if (obj[0x25].GetType() != typeof(DBNull)) // this.entCheck.Check_14
            {
                this._entCheck.AceiteCaja = Convert.ToBoolean(obj[0x25].ToString());
            }
            if (obj[0x26].GetType() != typeof(DBNull)) // this.entCheck.Check_15
            {
                this._entCheck.NeumaticoRepuesto = Convert.ToBoolean(obj[0x26].ToString());
            }
            if (obj[0x27].GetType() != typeof(DBNull)) // this.entCheck.Check_16
            {
                this._entCheck.AlineacionEjes = Convert.ToBoolean(obj[0x27].ToString());
            }
            if (obj[40].GetType() != typeof(DBNull)) // this.entCheck.Check_17
            {
                this._entCheck.Flexibles = Convert.ToBoolean(obj[40].ToString());
            }
            if (obj[0x29].GetType() != typeof(DBNull)) // this.entCheck.Check_18
            {
                this._entCheck.RegulacionFrenos = Convert.ToBoolean(obj[0x29].ToString());
            }
            if (obj[0x2a].GetType() != typeof(DBNull)) // this.entCheck.Check_19
            {
                this._entCheck.FrenoAuxiliar = Convert.ToBoolean(obj[0x2a].ToString());
            }
            if (obj[0x2b].GetType() != typeof(DBNull)) // this.entCheck.Check_20
            {
                this._entCheck.EstadoCajaCambio = Convert.ToBoolean(obj[0x2b].ToString());
            }
            if (obj[0x2c].GetType() != typeof(DBNull)) // this.entCheck.Check_21
            {
                this._entCheck.SistemaNeumatico = Convert.ToBoolean(obj[0x2c].ToString());
            }
            if (obj[0x2d].GetType() != typeof(DBNull)) // this.entCheck.Check_22
            {
                this._entCheck.EstadoCarroseria = Convert.ToBoolean(obj[0x2d].ToString());
            }
            if (obj[0x2e].GetType() != typeof(DBNull)) // this.entCheck.Check_23
            {
                this._entCheck.SistemaDireccion = Convert.ToBoolean(obj[0x2e].ToString());
            }
            if (obj[0x2f].GetType() != typeof(DBNull)) // this.entCheck.Check_24
            {
                this._entCheck.Tacografo = Convert.ToBoolean(obj[0x2f].ToString());
            }
            if (obj[0x30].GetType() != typeof(DBNull)) // this.entCheck.Check_25
            {
                this._entCheck.TapasCombustibles = Convert.ToBoolean(obj[0x30].ToString());
            }
            if (obj[0x31].GetType() != typeof(DBNull)) // this.entCheck.Check_26
            {
                this._entCheck.PotenciaMotor = Convert.ToBoolean(obj[0x31].ToString());
            }
            if (obj[50].GetType() != typeof(DBNull)) // this.entCheck.Check_27
            {
                this._entCheck.CamParachoque = Convert.ToBoolean(obj[50].ToString());
            }
            if (obj[0x33].GetType() != typeof(DBNull)) // this.entCheck.Check_28
            {
                this._entCheck.CadenaAmarre = Convert.ToBoolean(obj[0x33].ToString());
            }
            if (obj[0x34].GetType() != typeof(DBNull)) // this.entCheck.Check_29
            {
                this._entCheck.FugasAire = Convert.ToBoolean(obj[0x34].ToString());
            }
            if (obj[0x35].GetType() != typeof(DBNull)) // this.entCheck.Check_30
            {
                this._entCheck.Parabrisa = Convert.ToBoolean(obj[0x35].ToString());
            }
            if (obj[0x36].GetType() != typeof(DBNull)) // this.entCheck.Check_31
            {
                this._entCheck.FocosLucesViraje = Convert.ToBoolean(obj[0x36].ToString());
            }
            if (obj[0x37].GetType() != typeof(DBNull)) // this.entCheck.Check_32
            {
                this._entCheck.FocosLucesLaterales = Convert.ToBoolean(obj[0x37].ToString());
            }
            if (obj[0x38].GetType() != typeof(DBNull)) // this.entCheck.Check_33
            {
                this._entCheck.FocosLucesTraseras = Convert.ToBoolean(obj[0x38].ToString());
            }
            if (obj[0x39].GetType() != typeof(DBNull)) // this.entCheck.Check_34
            {
                this._entCheck.FocosLucesFreno = Convert.ToBoolean(obj[0x39].ToString());
            }
            if (obj[0x3a].GetType() != typeof(DBNull)) // this.entCheck.Check_35
            {
                this._entCheck.FocosLucesPatente = Convert.ToBoolean(obj[0x3a].ToString());
            }
            if (obj[0x3b].GetType() != typeof(DBNull)) // this.entCheck.Check_36
            {
                this._entCheck.FocosLucesRetroceso = Convert.ToBoolean(obj[0x3b].ToString());
            }
            if (obj[60].GetType() != typeof(DBNull)) // this.entCheck.Check_37
            {
                this._entCheck.Chicharras = Convert.ToBoolean(obj[60].ToString());
            }
            if (obj[0x3d].GetType() != typeof(DBNull)) // this.entCheck.Check_38
            {
                this._entCheck.Balatas = Convert.ToBoolean(obj[0x3d].ToString());
            }
            if (obj[0x3e].GetType() != typeof(DBNull)) // this.entCheck.Check_39
            {
                this._entCheck.Flexibles = Convert.ToBoolean(obj[0x3e].ToString());
            }
            if (obj[0x3f].GetType() != typeof(DBNull)) // this.entCheck.Check_40
            {
                this._entCheck.RegulacionFrenos = Convert.ToBoolean(obj[0x3f].ToString());
            }
            if (obj[0x40].GetType() != typeof(DBNull)) // this.entCheck.Check_41
            {
                this._entCheck.EjeFlotante = Convert.ToBoolean(obj[0x40].ToString());
            }
            if (obj[0x41].GetType() != typeof(DBNull)) // this.entCheck.Check_42
            {
                this._entCheck.EjeMedio = Convert.ToBoolean(obj[0x41].ToString());
            }
            if (obj[0x42].GetType() != typeof(DBNull)) // this.entCheck.Check_43
            {
                this._entCheck.EjeUltimo = Convert.ToBoolean(obj[0x42].ToString());
            }
            if (obj[0x43].GetType() != typeof(DBNull)) // this.entCheck.Check_44
            {
                this._entCheck.EstadoBarandas = Convert.ToBoolean(obj[0x43].ToString());
            }
            if (obj[0x44].GetType() != typeof(DBNull)) // this.entCheck.Check_45
            {
                this._entCheck.RampParachoque = Convert.ToBoolean(obj[0x44].ToString());
            }
            if (obj[0x45].GetType() != typeof(DBNull)) // this.entCheck.Check_46
            {
                this._entCheck.PatasApoyo = Convert.ToBoolean(obj[0x45].ToString());
            }
            if (obj[70].GetType() != typeof(DBNull)) // this.entCheck.Check_47
            {
                this._entCheck.Mangueras = Convert.ToBoolean(obj[70].ToString());
            }
            if (obj[0x47].GetType() != typeof(DBNull)) // this.entCheck.Check_48
            {
                this._entCheck.Guardafangos = Convert.ToBoolean(obj[0x47].ToString());
            }
            if (obj[0x48].GetType() != typeof(DBNull)) // this.entCheck.Check_49
            {
                this._entCheck.PlacaPatente = Convert.ToBoolean(obj[0x48].ToString());
            }
            if (obj[0x49].GetType() != typeof(DBNull)) // this.entCheck.Check_50
            {
                this._entCheck.EstadoPilares = Convert.ToBoolean(obj[0x49].ToString());
            }
            if (obj[0x4a].GetType() != typeof(DBNull)) // this.entCheck.Check_51
            {
                this._entCheck.CuerdaVida = Convert.ToBoolean(obj[0x4a].ToString());
            }
            if (obj[0x4b].GetType() != typeof(DBNull)) // this.entCheck.Check_52
            {
                this._entCheck.Carpas = Convert.ToBoolean(obj[0x4b].ToString());
            }
            if (obj[0x4c].GetType() != typeof(DBNull)) // this.entCheck.Check_53
            {
                this._entCheck.Cordeles = Convert.ToBoolean(obj[0x4c].ToString());
            }
            if (obj[0x4d].GetType() != typeof(DBNull)) // this.entCheck.Check_54
            {
                this._entCheck.Eslingas = Convert.ToBoolean(obj[0x4d].ToString());
            }
            if (obj[0x4e].GetType() != typeof(DBNull)) // this.entCheck.Check_55
            {
                this._entCheck.Cuartones = Convert.ToBoolean(obj[0x4e].ToString());
            }
            if (obj[0x4f].GetType() != typeof(DBNull)) // this.entCheck.Check_56
            {
                this._entCheck.FuncionamientoEjeFlotante = Convert.ToBoolean(obj[0x4f].ToString());
            }
            if (obj[80].GetType() != typeof(DBNull)) // this.entCheck.Check_57
            {
                this._entCheck.Poncho = Convert.ToBoolean(obj[80].ToString());
            }
            if (obj[0x51].GetType() != typeof(DBNull)) // this.entCheck.Check_58
            {
                this._entCheck.AlineacionEjes = Convert.ToBoolean(obj[0x51].ToString());
            }
            if (obj[0x52].GetType() != typeof(DBNull)) // this.entCheck.Check_59
            {
                this._entCheck.RampFugasAire = Convert.ToBoolean(obj[0x52].ToString());
            }
            if (obj[0x53].GetType() != typeof(DBNull)) // this.entCheck.Check_60
            {
                this._entCheck.CinturonSeguridad = Convert.ToBoolean(obj[0x53].ToString());
            }
            if (obj[0x54].GetType() != typeof(DBNull)) // this.entCheck.Check_61
            {
                this._entCheck.Botiquin = Convert.ToBoolean(obj[0x54].ToString());
            }
            if (obj[0x55].GetType() != typeof(DBNull)) // this.entCheck.Check_62
            {
                this._entCheck.TriangulosReflectantes = Convert.ToBoolean(obj[0x55].ToString());
            }
            if (obj[0x56].GetType() != typeof(DBNull)) // this.entCheck.Check_63
            {
                this._entCheck.LlaveRuedas3233Mm = Convert.ToBoolean(obj[0x56].ToString());
            }
            if (obj[0x57].GetType() != typeof(DBNull)) // this.entCheck.Check_64
            {
                this._entCheck.ExtintorChico = Convert.ToBoolean(obj[0x57].ToString());
            }
            if (obj[0x58].GetType() != typeof(DBNull)) // this.entCheck.Check_65
            {
                this._entCheck.ExtintorGrande = Convert.ToBoolean(obj[0x58].ToString());
            }
            if (obj[0x59].GetType() != typeof(DBNull)) // this.entCheck.Check_66
            {
                this._entCheck.GataHidraulica = Convert.ToBoolean(obj[0x59].ToString());
            }
            if (obj[90].GetType() != typeof(DBNull)) // this.entCheck.Check_67
            {
                this._entCheck.CunaSeguridad = Convert.ToBoolean(obj[90].ToString());
            }
            if (obj[0x5b].GetType() != typeof(DBNull)) // this.entCheck.Check_68
            {
                this._entCheck.Documentacion = Convert.ToBoolean(obj[0x5b].ToString());
            }
            if (obj[0x5c].GetType() != typeof(DBNull)) // this.entCheck.Check_69
            {
                this._entCheck.OtroPlacapantente = Convert.ToBoolean(obj[0x5c].ToString());
            }

            if (obj[0x5d].GetType() != typeof(DBNull))
            {
                this._entCheck.Folio = obj[0x5d].ToString();
            }
            if (obj[0x5e].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.kilometraje = Convert.ToInt32(Convert.ToDouble(obj[0x5e].ToString()));
            }
            if (obj[0x5f].GetType() != typeof(DBNull))
            {
                this._entCheck.EntCamion.venRevTec = Convert.ToDateTime(obj[0x5f].ToString());
            }
            if (obj[0x60].GetType() != typeof(DBNull))
            {
                this._entCheck.EntRampla.venRevTec = Convert.ToDateTime(obj[0x60].ToString());
            }
            if (obj[0x61].GetType() != typeof(DBNull))
            {
                this._entCheck.HoraLlegada = obj[0x61].ToString();
            }
            return this._entCheck;
        }

        private static TallChecklist ReadEntityCheckParte(object[] obj)
        {
            TallChecklist checklist = new TallChecklist
            {
                EntCamion = new mant_prod_centroCosto(),
                EntRampla = new mant_prod_centroCosto()
            };
            if (obj[0].GetType() != typeof(DBNull))
            {
                checklist.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                checklist.IdBodega = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                checklist.IdCamion = Convert.ToInt32(obj[2].ToString());
                checklist.EntCamion.idCentroCosto = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                checklist.NombreConductor = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.idCentroCosto = Convert.ToInt32(obj[4].ToString());
                checklist.IdRampla = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                checklist.IdUsuarioCreador = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                checklist.FechaIngreso = Convert.ToDateTime(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.modelo = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.marca = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.ano = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.numinterno = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.patente = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.kilometraje = Convert.ToInt32(Convert.ToDouble(obj[12].ToString()));
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.modelo = obj[13].ToString();
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.marca = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.ano = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.numinterno = obj[0x10].ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.patente = obj[0x11].ToString();
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                checklist.IdConductor = Convert.ToInt32(obj[0x12].ToString());
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                checklist.RutConductor = obj[0x13].ToString();
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                checklist.EntCamion.ultimokilometraje = Convert.ToInt32(Convert.ToDouble(obj[20].ToString()));
            }
            if (obj[0x15].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.ultimokilometraje = Convert.ToInt32(Convert.ToDouble(obj[0x15].ToString()));
            }
            if (obj[0x16].GetType() != typeof(DBNull))
            {
                checklist.FechaEntrega = Convert.ToDateTime(obj[0x16].ToString());
            }
            if (obj[0x17].GetType() != typeof(DBNull))
            {
                checklist.IdEstado = Convert.ToInt32(obj[0x17].ToString());
            }
            if (obj[0x18].GetType() != typeof(DBNull))
            {
                checklist.Folio = obj[0x18].ToString();
            }
            if (obj[0x19].GetType() != typeof(DBNull))
            {
                checklist.EntRampla.kilometraje = Convert.ToInt32(Convert.ToDouble(obj[0x19].ToString()));
            }
            return checklist;
        }
    }
}

