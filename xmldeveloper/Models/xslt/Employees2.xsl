<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="xml" encoding = "UTF-8" indent = "yes"/>

	<xsl:key name="groups" match="/Pay//item[@name and @surname]"	use="concat(@name, @surname)" />
	<xsl:key name="groups2"	match="/Pay//item" use="concat(@name, @surname)" />

	<xsl:template match="/">
		<xsl:choose>
			<xsl:when test="/Pay//item">
				<xsl:element name="Employees">
					<xsl:variable name="names" select="/Pay/*/item[generate-id(.) = generate-id(key('groups',concat(@name, @surname)))]" />
					<xsl:for-each select="$names">

						<Employee name="{@name}" surname="{@surname}">
							<xsl:variable name="amount" select="key('groups2',concat(@name, @surname))" />
							<xsl:for-each select="$amount">
								<Salary amount="{@amount}" mount="{@mount}">
								</Salary>
							</xsl:for-each>
						</Employee>

					</xsl:for-each>
				</xsl:element>
			</xsl:when>
		</xsl:choose>
	</xsl:template>


	<xsl:template match="*|@*">
		<!-- для всех тегов и атрибутов, которые не попали под прошлый match -->
		Hello World
	</xsl:template>


</xsl:stylesheet>

