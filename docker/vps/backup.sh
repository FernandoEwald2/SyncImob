#!/usr/bin/env bash
# Backup diário do banco da aplicação de imóveis, mantendo os últimos 14 dias.
#
# Agendar (como root):  crontab -e   e adicionar a linha:
#   40 3 * * * /opt/imoveis/docker/vps/backup.sh >> /var/log/imoveis-backup.log 2>&1
#
# Usuário e banco vêm das variáveis do próprio container do Postgres; o .env não é lido.
#
# Restaurar um backup:
#   gunzip -c /var/backups/imoveis/ARQUIVO.sql.gz | docker exec -i imoveis-postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'
set -euo pipefail

DESTINO="${BACKUP_DIR:-/var/backups/imoveis}"
mkdir -p "$DESTINO"
chmod 700 "$DESTINO"
ARQUIVO="$DESTINO/imoveis-$(date +%Y%m%d-%H%M%S).sql.gz"

umask 077
docker exec imoveis-postgres sh -c 'pg_dump -U "$POSTGRES_USER" -d "$POSTGRES_DB" --no-owner' | gzip > "$ARQUIVO"
find "$DESTINO" -name 'imoveis-*.sql.gz' -mtime +14 -delete

echo "$(date '+%F %T') backup criado: $ARQUIVO ($(du -h "$ARQUIVO" | cut -f1))"
