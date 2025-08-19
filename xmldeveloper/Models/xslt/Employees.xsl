<xsl:stylesheet version="1.0" xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="xml" encoding = "utf-8" indent = "yes"/>

	<xsl:key name="groups" match="/pricelist/book/author" use="." />

	
	
	<xsl:template match="/">
		<xsl:element name="root">
		<xsl:variable name="names" select="/pricelist/book/author[generate-id(.) = generate-id(key('groups',.))]" />
		<xsl:for-each select="$names">
			<xsl:copy-of select="." />
		</xsl:for-each>
		</xsl:element>
	</xsl:template>
</xsl:stylesheet>